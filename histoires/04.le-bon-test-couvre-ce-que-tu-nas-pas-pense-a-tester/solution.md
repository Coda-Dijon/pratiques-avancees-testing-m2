# Histoire 4 - Le bon test couvre ce que tu n'as pas pensé à tester
Durant cette étape :
- Écrire des générateurs et des propriétés avec [`FsCheck`](https://fscheck.github.io/FsCheck/Properties.html), en async
- Trouver trois vrais bugs que ni les exemples, ni la couverture, ni les mutants n'avaient vus
- Tester un aller-retour avec un vrai Postgres

## Ajouter la dépendance
```bash
dotnet add package FsCheck.Xunit
```

🔵 `FsCheck.Fluent` contient l'API pensée pour du C#. L'autre namespace, `FsCheck.FSharp`, est à éviter ici.

🔵 `FsCheck` et `NFluent` ont chacun une classe `Check`. Dans un fichier qui utilise les deux : `using Check = NFluent.Check;`

## Propriété sur `Tirer` : un invariant
```csharp
[Property]
public async Task<bool> RetireExactementUneBalle(NonEmptyString nom, PositiveInt ballesInitiales)
{
    var partieDeChasse = AvecUnePartieDeChasseExistante(
        UnePartieDeChasseDuBouchonnois()
            .SurUnTerrainRicheEnGalinettes()
            .Avec(UnChasseurArmé(nom.Get, ballesInitiales.Get))
    );

    await PartieDeChasseService.Tirer(partieDeChasse.Id, nom.Get);

    return Repository.SavedPartieDeChasse()!.Chasseurs.Single().BallesRestantes == ballesInitiales.Get - 1;
}
```

`NonEmptyString` et `PositiveInt` sont fournis par `FsCheck` : pas de générateur à écrire. `Task<bool>` suffit pour une propriété asynchrone.

### On vérifie qu'elle peut échouer
Avec le mutant `BallesRestantes -= 2;` :

```text
Falsifiable, after 1 test (1 shrink)
Original:
(NonEmptyString "1", PositiveInt 1)
Shrunk:
(NonEmptyString "a", PositiveInt 1)
```

Le `shrinking` ramène toujours vers le cas le plus simple : un nom d'une lettre, une seule balle.

## Propriétés sur `Demarrer`
Les générateurs vivent dans `Unit/Service/Générateurs.cs`. La règle principale est un succès sous précondition :

```csharp
[Property]
public FsCheck.Property Sur1TerrainAvecGalinettesEtDesChasseursArmésLaPartieDémarre()
    => Prop.ForAll(TerrainRicheEnGalinettes, GroupeDeChasseursArmés, async (terrain, chasseurs) =>
    {
        var id = await PartieDeChasseService.Demarrer(terrain, chasseurs);

        return Repository.SavedPartieDeChasse()!.Id == id;
    });
```

## Bug n°1 : le chasseur aux balles négatives
L'exemple disait `0 balle`. La règle dit *"tout ce qui n'est pas au moins une balle"* :

```text
Falsifiable, after 1 test
struct ("b", 309)
seq [struct ("Pb", 909); struct (";", -41)]
Expected true, got false.
```

Un chasseur à -41 balles démarre la partie. Et comme `Tirer` ne s'arrête qu'à 0, il peut tirer sans jamais manquer de balles. On corrige `== 0` en `<= 0`.

🔵 `RejoindreLaPartie` (Histoire 3) n'avait pas ce bug : ses tests couvraient 0 **et** -1.

## Bug n°2 : deux Raymond dans la même partie
*"Dans une partie démarrée, chaque chasseur peut tirer toutes ses balles"* :

```text
Falsifiable, after 4 tests (3 shrinks)
Original:
seq [struct ("Bernard", 3); struct ("Robert", 2); struct ("Léon", 1); struct ("Raymond", 5); ...]
Shrunk:
seq [struct ("Raymond", 5); struct ("Raymond", 5)]
TasPlusDeBallesMonVieuxChasseALaMain
```

Avec des homonymes, seul le premier tire. Le second garde ses balles jusqu'à la fin de la partie.

🔵 Ce n'est pas qu'un bug, c'est une question au métier : que veut-on faire de deux Raymond ? La réponse existe déjà pour `RejoindreLaPartie` : un nom n'apparaît qu'une fois. On applique la même règle au démarrage, avec `ImpossibleDeDémarrerUnePartieAvecDesHomonymes`.

🔴 La correction fait échouer... la propriété principale : son générateur produisait parfois des homonymes sans qu'on le sache. La précondition était incomplète, on la précise (`SansHomonymes`). **Écrire une propriété force à dire toute la règle.**

### Aider le `shrinking`
Un générateur maison ne sait pas simplifier ses valeurs. On lui apprend à retirer un chasseur à la fois :

```csharp
private static IEnumerable<List<Chasseur>> SansUnDesChasseurs(List<Chasseur> chasseurs)
    => chasseurs.Count == 1
        ? []
        : chasseurs.Select((_, retiré) => chasseurs.Where((_, i) => i != retiré).ToList());
```

C'est ce qui transforme un groupe quelconque en deux Raymond, rien d'autre.

## Une propriété peut mentir aussi
On relance `Stryker` : 98,21 %, 2 survivants, tous les deux du même genre.

```diff
- if (chasseur.nbBalles <= 0)
+ if (chasseur.nbBalles < 0)
```

Le générateur choisissait un nombre entre -1000 et 0 : le 0, le cas le plus important, ne sortait presque jamais. On insiste sur la frontière :

```csharp
private static readonly Gen<int> AucunOuMoins =
    Gen.OneOf(Gen.Constant(0), Gen.Choose(-1000, -1));
```

Score de 100 %. Un générateur se teste, lui aussi : le Mutation Testing est fait pour ça.

## Aller-retour avec Postgres
```csharp
[Property(MaxTest = 50)]
public Property SauvegarderPuisRelireNePerdRien()
    => Prop.ForAll(UnePartie, async partie =>
    {
        await _repository.Save(partie);

        VérifierQueRienNeChange(partie, await _repository.GetById(partie.Id));
    });
```

La même propriété sur le mapping seul passe du premier coup. Ce qui échoue ensuite vient donc de la base.

### Bug n°3 : le caractère nul
```text
Npgsql.PostgresException : 22021: invalid byte sequence for encoding "UTF8": 0x00
```

Postgres ne sait pas stocker le caractère `\0` dans un texte. Un utilisateur peut-il l'envoyer ? Oui, `"D\u0000d"` est du JSON valide : l'API répond 500.

On le refuse à l'entrée du système, avec un convertisseur JSON (`TexteSansCaractèreNul`) : réponse 400, vérifiée par un test d'intégration. Le générateur peut alors exclure ce caractère, **parce que** l'API garantit qu'il n'arrive jamais jusque-là.

### Une différence acceptée : la précision des dates
```text
The checked string:  "Date":"2024-11-15T21:08:14.209873"
The expected string: "Date":"2024-11-15T21:08:14.2098733"
```

.NET compte par pas de 100 nanosecondes, Postgres s'arrête à la microseconde. Personne ne départagera deux tirs à une nanoseconde près : on accepte, et on l'écrit à côté du générateur.

🔵 Même symptôme, deux décisions opposées : on corrige l'un, on accepte l'autre. L'outil trouve l'écart, il ne dit pas s'il est grave.

## Exemples ou propriétés ?
Les deux. `AvecPlusieursChasseurs` (Histoire 3) documente un cas concret, avec sa sortie complète. Les propriétés balaient l'espace des possibles autour. Les anciens exemples d'échec de `Demarrer`, eux, sont devenus inutiles : la propriété les contient.

## Reflect
- Les trois bugs étaient là avec 100 % de couverture, et les deux du métier avec 100 % de score de mutation. Un mutant modifie le code qui existe, une propriété explore les entrées auxquelles personne n'a pensé.
- Chaque échec affiche une graine (`Replay`) : on peut rejouer exactement le même cas, même si les valeurs sont aléatoires. Le temps figé (Histoire 1) reste indispensable pour cela.
- 50 allers-retours en base coûtent environ une seconde. Le nombre de cas est un réglage : peu à chaque commit, beaucoup la nuit. On y revient dans l'histoire sur la CI.

## Le résultat dans le code
- `src/back/Bouchonnois.Tests/Unit/Service/` : `Générateurs.cs`, `DemarrerUnePartieDeChasse.cs`, `Tirer.cs`
- `src/back/Bouchonnois.IntegrationTests/AllerRetourTests.cs`
- `src/back/Bouchonnois/Service/PartieDeChasseService.cs` : balles négatives et homonymes refusés
- `src/back/Bouchonnois.Api/TexteSansCaractèreNul.cs`
