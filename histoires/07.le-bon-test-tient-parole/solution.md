# Histoire 7 - Le bon test tient parole
Durant cette étape :
- Écrire les contrats des deux consommateurs de l'API avec [`Pact`](https://docs.pact.io/)
- Les faire vérifier par la vraie API, avec sa vraie base
- Demander au `Pact Broker` si on peut livrer

## Le point de départ
Dans l'histoire 6, renommer `Status` en `Statut` laissait 95 tests verts. Seul le test de bout en bout devenait rouge, avec un message muet : `element(s) not found`. On cherche un test qui nomme le champ manquant et le service cassé.

## Le contrat de l'alerte
```bash
dotnet add Alerte.Tests package PactNet
```

`Bulletin.cs` lit deux champs, `terrain` et `status`. Le contrat n'en demande pas plus : l'API reste libre de changer les cinq autres.

```csharp
[Theory]
[InlineData("une partie en cours", "EnCours", "Danger")]
[InlineData("une partie à l'apéro", "Apéro", "Prudence")]
[InlineData("une partie terminée", "Terminée", "Tranquille")]
public async Task LeStatutDUnePartieDécideDuBulletin(string situation, string status, string niveau)
```

Le test va jusqu'au bulletin : il prouve que le vrai `ClientDuBouchonnois` sait lire la réponse, et que chaque statut a l'effet attendu.

## La vérification par l'API
```bash
dotnet add Bouchonnois.IntegrationTests package PactNet
dotnet add Bouchonnois.IntegrationTests package PactNet.Output.Xunit
```

```csharp
Contrats(vérificateur.WithHttpEndpoint(bouchonnois.Adresse))
    .WithProviderStateUrl(new Uri(bouchonnois.Adresse, SituationsDeDépart.Chemin))
    .Verify();
```

Les situations de départ sont ajoutées par un `IStartupFilter` enregistré dans `ConfigureTestServices` : la route `/situations` n'existe pas dans l'API livrée. Chaque situation vide la base, puis sauvegarde une partie avec le vrai repository.

🔵 Une situation inconnue lève une exception. Sans cela, une faute de frappe dans un contrat donnerait une base vide, et un échec difficile à comprendre.

### Le contrat qui ment
Première version du corps attendu :

```csharp
Match.MinType(new { terrain = Match.Type("Pitibon sur Sauldre"), status }, 1)
```

Avec `p.status AS Statut`, la vérification échoue. Avec `lower(p.status) AS Status`, elle reste **verte** pour l'alerte : l'API répond `encours`, et l'habitant sort.

`MinType` veut dire « un tableau d'éléments du même type », et cette règle s'applique à tout ce qu'il contient. `status` y devient « un texte, n'importe lequel ». Comme `Bulletin.cs` compare la valeur, le contrat doit l'exiger :

```diff
- status
+ status = Match.Equality(status)
```

```text
$[0].status -> Expected 'encours' (String) to be equal to 'EnCours' (String)
```

Même leçon que pour un test classique (Histoire 1) : un contrat qu'on n'a jamais vu échouer ne compte pas.

## Le contrat du front
```bash
npm install --save-dev @pact-foundation/pact
```

Les vraies fonctions de `api.ts` appellent `/api/...`. Le test remplace ce préfixe par l'adresse de la `fake` API, comme `nginx` le fait en vrai.

Le message d'un refus est affiché tel quel. Le front exige donc un texte dans `detail`, mais pas **ce** texte : l'API peut corriger une faute d'orthographe sans casser personne.

### Ce que les contrats répondent
| Changement dans l'API | Front | Alerte |
|---|---|---|
| `Status` devient `Statut` | cassé | cassée |
| `EnCours` devient `encours` | cassé | cassée |
| `nbGalinettes` retiré de la liste | cassé | rien |
| `GET /parties/{id}/status` supprimé | rien | rien |

Aucun consommateur connu n'utilise `GET /parties/{id}/status`. On peut envisager de le supprimer, à condition que **tous** les consommateurs aient écrit un contrat.

## Peut-on livrer ?
Quand `PACT_BROKER_URL` est définie, le même test lit les contrats dans le broker et y publie son résultat :

```csharp
.WithPactBrokerSource(new Uri(broker), options => options
    .ConsumerVersionSelectors(
        new ConsumerVersionSelector { MainBranch = true },
        new ConsumerVersionSelector { DeployedOrReleased = true })
    .PublishResults(version))
```

On vérifie les contrats de `main` **et** ceux en production : un consommateur peut avoir une version de retard.

Après le renommage, l'API `2.0` demande la permission :

```text
Computer says no ¯\_(ツ)_/¯

CONSUMER | C.VERSION | PROVIDER    | P.VERSION | SUCCESS?
---------|-----------|-------------|-----------|---------
Alerte   | 1.0       | Bouchonnois | 2.0       | false
Front    | 1.0       | Bouchonnois | 2.0       | false
```

La commande sort en erreur : dans un pipeline, elle bloque la livraison.

⚠️ Tant que rien n'est déclaré en production, `can-i-deploy` répond **oui** : il n'y a personne à casser. Oublier `record-deployment` donne donc un feu toujours vert.

### Renommer sans casser
C'est un [`Parallel Change`](https://martinfowler.com/bliki/ParallelChange.html) :
1. **Ajouter** : l'API envoie `status` et `statut`.
2. **Migrer** : le front et l'alerte lisent `statut`, chacun à son rythme, et changent leur contrat.
3. **Retirer** : plus aucun contrat en production ne demande `status`, `can-i-deploy` dit oui.

Trois étapes, au moins quatre livraisons, pour un mot. La vraie question est peut-être : en avait-on besoin ?

## Reflect
- **OpenAPI** décrit tout ce que l'API sait faire. Les contrats disent ce dont on se sert vraiment, et par qui.
- Un contrat vert ne dit pas que le conseil est **bon**, seulement que les deux services se comprennent. Les règles du bulletin restent testées dans `BulletinTests.cs`.
- Avec une seule équipe et un seul dépôt, les fichiers commités suffisent souvent, sans broker. Il devient utile quand les services se livrent séparément.
- Face à des consommateurs inconnus, personne n'écrira de contrat. On passe alors par une API versionnée, et une politique de fin de vie annoncée.

## Le résultat dans le code
- `src/back/Alerte.Tests/ContratAvecLeBouchonnoisTests.cs`
- `src/front/src/contrat.test.ts`
- `src/back/Bouchonnois.IntegrationTests/ContratsTests.cs` : la vérification et les situations de départ
- `src/contrats/` : les deux contrats générés, à commiter
- `src/docker-compose.yml` : le broker et son client, dans le profil `contrats`
