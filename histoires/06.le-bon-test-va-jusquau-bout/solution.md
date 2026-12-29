# Histoire 6 - Le bon test va jusqu'au bout
Durant cette étape :
- Classer les tests écrits depuis l'histoire 1, et voir ce qui manque
- Distinguer les tests d'intégration `narrow` et `broad`
- Écrire un seul test de bout en bout avec [`Playwright`](https://playwright.dev/)
- Mesurer ce qu'il coûte, et ce qu'il n'explique pas

## La pyramide de ce système
Au tag `histoire-5-fin`, 95 tests :

| Étage | Tests | Combien | Durée |
|---|---|---|---|
| Bout en bout | aucun | 0 | |
| `Broad Integration Tests`, avec Postgres | `PartiesApiTests` (10), `JournalEnDirectTests` (3), `PostgresPartieDeChasseRepositoryTests` (3), `SauvegarderPuisRelireNePerdRien` (1) | 17 | 4 s, plus le démarrage de Postgres |
| `Narrow Integration Tests`, sans la base | `api.test.ts` face à une fausse API (5), `VersLesTablesPuisVersLeDomaineNePerdRien` (1) | 6 | moins d'une seconde |
| Unitaires | `Bouchonnois.Tests` (53), `Alerte.Tests` (4), le reste du front (7) | 64 | environ 1 s par projet |
| Hors pyramide | `Bouchonnois.ArchitectureTests` | 8 | 3 s |

🔵 L'étage `broad` est presque trois fois plus large que le `narrow`. `UneDemandeInvalideEstRefusée` a besoin d'un Postgres démarré pour vérifier un refus que le métier décide seul : avec un repository en mémoire, ce test descendrait d'un étage. À l'inverse, seul un vrai Postgres peut révéler la précision des dates perdue (Histoire 4).

### Ceux qui rentrent mal
- **Une propriété** choisit ses données autrement. `RetireExactementUneBalle` est unitaire, `VersLesTablesPuisVersLeDomaineNePerdRien` est `narrow`, `SauvegarderPuisRelireNePerdRien` est `broad` : même technique, trois étages.
- **Une approbation** compare autrement. Nos golden masters sont unitaires, on pourrait en écrire sur l'API.
- **Une règle d'architecture** lit le code compilé, sans exécuter le métier. Elle n'a pas d'étage.
- **`Stryker`** ne teste pas le code, il teste les tests.
- **`Acceptance/ScenarioTests`** porte un grand nom, mais utilise un faux repository. Il est unitaire par sa taille, d'acceptation par son lecteur.

## Le symptôme : 95 tests verts
`Status` devient `Statut` dans `RésuméDePartie` et dans la requête SQL. Tout reste vert : 83 tests back, 12 tests front. Et pourtant, avec une partie en cours :

```json
{ "niveau": "Tranquille", "conseil": "Aucune chasse en cours : vous pouvez sortir sans danger" }
```

Côté front, la liste des parties est une page blanche.

| Suite | Pourquoi elle ne voit rien |
|---|---|
| `Bouchonnois.IntegrationTests` | elle relit la réponse avec `RésuméDePartie`, renommé lui aussi : les deux côtés changent ensemble |
| `Alerte.Tests` | elle fabrique elle-même ses parties, sans jamais lire de JSON |
| `src/front` | `fetch` est remplacé par une réponse écrite à la main |

🔵 Le plus grave n'est pas l'erreur, c'est le silence. En JSON, un champ absent devient `null`, et l'alerte conclut qu'aucune chasse n'est en cours.

## Un seul parcours
```bash
docker compose up --build        # depuis src
npm ci                           # depuis src/e2e
npx playwright install chromium
npx playwright test
```

Le test démarre une partie, la retrouve dans la liste, tire, interroge l'alerte, puis prend l'apéro. Les `Page Objects` savent cliquer, le test sait ce qu'il attend : aucune vérification ne se cache dans `pages/`.

### Le test instable
La première version enchaînait directement :

```diff
- await formulaire.demarrer({ terrain, ... })
+ const nouvelle = await formulaire.demarrer({ terrain, ... })
+ await expect(nouvelle.titre).toHaveText(terrain)

  const parties = await new PartiesPage(page).ouvrir()
```

Un clic n'attend pas la réponse de l'API. Le navigateur repartait vers la liste, et la partie n'existait pas encore.

| Sans l'attente | Échecs |
|---|---|
| les tout premiers lancements, à froid | 2 sur 3 |
| seul, système chaud | 0 sur 15 |
| quatre navigateurs en parallèle | 3 sur 20 |

Avec l'attente : 30 verts sur 30, à quatre en parallèle. C'est le test « vert chez moi, rouge en CI » : le défaut est toujours là, seule la charge le révèle.

### Une base partagée
Rien ne vide la base entre deux lancements. Un nom de terrain unique (`crypto.randomUUID()`) rend le test indépendant de ce que les autres ont laissé. Pour la même raison, il ne vérifie pas que l'alerte redevient « Tranquille » à la fin : la partie d'un autre test peut être encore en cours.

## Trois pannes
| Panne | Message du test |
|---|---|
| `Status` renommé en `Statut` | `element(s) not found`, et une capture d'écran blanche |
| API arrêtée | attendu « Pitibon sur Sauldre … », reçu « Démarrer une partie » |
| Alerte arrêtée | `connect ECONNREFUSED 127.0.0.1:8081` |

Le renommage est le cas le plus parlant :
- l'échec se voit dans le **front**, alors que la cause est dans l'**API**
- le test s'arrête là : il ne dit **jamais** que l'alerte ment aux habitants, alors que c'est le plus grave
- il a fallu reconstruire et redémarrer (plus de 10 secondes, images déjà en cache), puis attendre 5 secondes un badge qui ne viendra pas

## Reflect
- Un E2E vert traverse tout : navigateur, `nginx`, API, base, alerte. C'est pour ça qu'il rassure. C'est aussi pour ça que, rouge, il peut accuser n'importe lequel des cinq.
- Une suite qu'on relance « au cas où » ne protège plus : le jour d'une vraie panne, on la relancera aussi.
- On garde peu d'E2E, sur les parcours dont la panne coûte le plus cher. Les cas particuliers (plus de balles, apéro déjà en cours) restent dans les tests du métier.
- Vérifier une flèche sans tout démarrer : c'est l'Histoire 7.

## Le résultat dans le code
- `src/e2e/tests/partie-de-chasse.spec.ts`
- `src/e2e/pages/` : les `Page Objects`, déjà présents au départ
