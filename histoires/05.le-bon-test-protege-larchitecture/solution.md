# Histoire 5 - Le bon test protège l'architecture
Durant cette étape :
- Écrire des règles d'architecture avec [`ArchUnitNET`](https://github.com/TNG/ArchUnitNET)
- Comprendre ce qu'une règle inspecte réellement (le compilé, pas le texte source)
- Déplacer un port (`Ports & Adapters`) vers le `Domain`, et protéger son adapter
- Voir chaque règle échouer avant de lui faire confiance

## Un projet à part
```bash
dotnet new xunit -o Bouchonnois.ArchitectureTests
dotnet add Bouchonnois.ArchitectureTests package TngTech.ArchUnitNET.xUnit
dotnet add Bouchonnois.ArchitectureTests reference Bouchonnois.Api
dotnet sln Bouchonnois.slnx add Bouchonnois.ArchitectureTests
```

🔵 Ces tests doivent connaître l'API et l'infrastructure. Les mettre dans `Bouchonnois.Tests` ferait dépendre les tests du métier d'ASP.NET et de Postgres : le couplage qu'on cherche justement à éviter. `Stryker` les relancerait aussi pour chaque mutant.

## Charger le code compilé
```csharp
public static class LArchitecture
{
    public static readonly Architecture DuBouchonnois =
        new ArchLoader()
            .LoadAssemblies(
                typeof(PartieDeChasseService).Assembly,
                typeof(Persistance).Assembly,
                typeof(Program).Assembly,
                // Chargées pour pouvoir interdire d'en dépendre
                typeof(SqlMapper).Assembly,
                typeof(NpgsqlConnection).Assembly)
            .Build();

    public static void Vérifier(this IArchRule règle) => règle.Check(DuBouchonnois);
}
```

## Première règle : le domaine ne dépend de rien
```csharp
[Fact]
public void LeDomaineNeDépendDeRien()
    => Types().That().Are(LeDomaine).Should()
        .NotDependOnAny(LesServices).AndShould()
        .NotDependOnAny(LInfrastructure).AndShould()
        .NotDependOnAny(LApi)
        .Vérifier();
```

### Surprise : le test passe au vert
Le `using Bouchonnois.Service;` mort est toujours dans `PartieDeChasse.cs`, et la règle est **verte**. Ce n'est pas un bug : `ArchUnitNET` inspecte l'assembly compilée. Un `using` inutilisé n'y laisse aucune trace.

La règle ne hurle donc pas sur du bruit cosmétique, seulement sur de vrais couplages.

### On prouve qu'elle sait échouer
On ajoute temporairement un vrai couplage, une propriété de type `PartieDeChasseService` dans `PartieDeChasse` :

```text
"Types that are Le domaine should not depend on any Les services and should not depend on any L'infrastructure and should not depend on any L'API" failed:
	Bouchonnois.Domain.PartieDeChasse does depend on "Bouchonnois.Service.PartieDeChasseService"
```

Rouge, avec la classe et la dépendance en cause. On annule. Et on supprime le `using` mort : la règle ne l'exige pas, mais du code mort reste du code mort (Histoire 3).

## Le port rejoint le domaine
`IPartieDeChasseRepository` exprime un besoin du métier : *"je dois pouvoir sauvegarder et retrouver une partie de chasse"*. C'est un port, il part dans `Bouchonnois.Domain`. `PostgresPartieDeChasseRepository`, l'adapter, reste dans l'infrastructure.

```csharp
[Fact]
public void UnRepositoryImplémenteLePortDuDomaine()
    => Classes().That()
        .ResideInNamespaceMatching(@"^Bouchonnois\.Repository$").Should()
        .ImplementInterface(typeof(IPartieDeChasseRepository))
        .Vérifier();
```

Le port de lecture, `IPartieDeChasseQueryRepository`, reste dans l'infrastructure : c'est l'API qui l'utilise pour afficher une liste, aucune règle métier n'en dépend.

## L'API ne parle pas à la base
Le code du collègue pressé compile sans broncher : `Dapper` et `Npgsql` arrivent dans l'API par transitivité, via l'infrastructure. Le compilateur ne protège donc pas cette frontière, la règle si :

```csharp
[Fact]
public void LApiNAccèdePasAuxDonnéesElleMême()
    => Types().That().Are(LApi).Should()
        .NotDependOnAny(LAccèsAuxDonnées)
        .Vérifier();
```

```text
"Types that are L'API should not depend on any Dapper et Npgsql" failed:
	Bouchonnois.Api.PartiesEndpoints does depend on "Npgsql.NpgsqlDataSource"
```

### Qui protège quoi ?
| Frontière | Protégée par |
|---|---|
| le métier n'utilise ni l'infrastructure, ni l'API | le compilateur : le projet `Bouchonnois` ne référence aucun autre projet |
| le domaine n'utilise pas les services | la règle : ils sont dans le même projet |
| l'API n'utilise ni `Dapper` ni `Npgsql` | la règle : la dépendance est transitive |
| un repository implémente le port | la règle |

🔵 Une frontière tenue par le compilateur est la moins chère de toutes. Avant d'écrire une règle, demande-toi si un découpage en projets ne suffirait pas. Et inversement : si un jour les projets fusionnent, la règle reste.

## Des règles d'équipe
```csharp
// En async, Task sans résultat est l'équivalent de void
[Fact]
public void UneMéthodeGetRenvoieQuelqueChose()
    => LesMéthodes().HaveNameMatching("^Get[A-Z]").Should()
        .NotHaveReturnType(typeof(void)).AndShould()
        .NotHaveReturnType(typeof(Task))
        .Vérifier();
```

Une règle qui n'interdirait que `void` laisserait passer `Task GetPartie()` : le passage à l'async l'aurait vidée de son sens, sans qu'aucun test ne devienne rouge.

### Le piège du `Given` vide
Aucune méthode du projet ne s'appelle `Is...`, `Has...` ou `Set...`. La règle échoue :

```text
"Method members that are declared in Nos types and are no constructors and have name matching "^(Is|Has)[A-Z]" should have return type "System.Boolean"" failed:
	The rule requires positive evaluation, not just absence of violations. Use WithoutRequiringPositiveResults() or improve your rule's predicates.
```

Une règle sur un ensemble vide serait vraie sans avoir rien vérifié. La librairie refuse ce faux vert, et c'est à nous de décider :
- **Le vide est une erreur**, une faute de frappe dans un namespace par exemple : on corrige la règle. C'est le cas le plus fréquent, et le plus dangereux.
- **Le vide est normal** : la convention attend la première méthode concernée. On l'assume avec `.WithoutRequiringPositiveResults()`, et on dit pourquoi en commentaire.

## Reflect
- Les huit règles ont toutes été vues rouges, chacune sur une violation introduite exprès. Sans cela, rien ne distingue une règle qui protège d'une règle mal écrite.
- Une suite 100% verte peut cohabiter avec une architecture qui part en vrille : aucun test des Histoires 1 à 4 ne regarde qui dépend de qui.
- Toutes les règles ne se valent pas. Celle sur l'accès aux données protège un choix coûteux à défaire. Celle sur le `I` des interfaces, un simple `analyzer` la vérifierait dans l'IDE, encore plus tôt.

## Le résultat dans le code
- `src/back/Bouchonnois.ArchitectureTests/` : `LArchitecture.cs`, `RèglesDeDépendance.cs`, `ConventionsDeLÉquipe.cs`
- `src/back/Bouchonnois/Domain/IPartieDeChasseRepository.cs` : déplacé depuis `Repository/`
- `src/back/Bouchonnois/Domain/PartieDeChasse.cs` : `using` mort supprimé
