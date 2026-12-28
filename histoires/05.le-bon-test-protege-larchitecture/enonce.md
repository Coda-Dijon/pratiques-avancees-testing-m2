# Histoire 5 : Le bon test protège l'architecture
> "Architecture represents the significant design decisions that shape a system... the important stuff. Whatever that is." — Ralph Johnson

> Point de départ : ton code de l'histoire précédente, ou la branche `solutions/04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester`.

## Un `using` qui n'a rien à faire là
Ouvre `src/back/Bouchonnois/Domain/PartieDeChasse.cs`. Première ligne du fichier :

```csharp
using Bouchonnois.Service;

namespace Bouchonnois.Domain
{
    public class PartieDeChasse
    {
        ...
    }
}
```

Une classe du `Domain` - le cœur métier, chasseurs, terrain, statut, historique - qui importe le namespace `Service`. Relis le reste du fichier : ce `using` n'est utilisé nulle part. Aucune propriété, aucun champ, aucune signature ne référence quoi que ce soit venant de `Service`.

Les Histoires 1 à 4 ont rendu la suite de tests fiable, lisible, et large. Tout est vert. Le build compile sans warning. Et pourtant, rien dans tout ça n'a de raison de remarquer cette ligne : un `using` inutile ne casse aucun test, ne fait échouer aucune assertion, ne baisse pas le `coverage`. Il est juste... là, invisible, jusqu'à ce qu'un œil humain tombe dessus par hasard - ou jamais.

## Ta mission (partie 1)
- Pourquoi ce `using` a-t-il pu survivre sans que personne ne s'en aperçoive ? Qu'est-ce que ça te dit sur ce que couvrent vraiment les tests des Histoires précédentes ?
- Le `Domain` est censé être le cœur du système - les règles métier, indépendantes de toute technique. `Service` orchestre des cas d'utilisation. `Repository` gère la persistance. Dans quel sens ces dépendances devraient-elles aller ? Que se passerait-il si `Domain` dépendait vraiment de `Service` ?
- Est-ce qu'un test `example-based` (Histoire 1-3) ou un test de propriété (Histoire 4) pourrait attraper ce genre de problème ? Sur quoi portent-ils, au juste - le comportement, ou la structure ?

Note tes réponses, on va y revenir.

## Le concept : Architecture (Unit) Tests
Un test classique vérifie un **comportement** : *"si j'appelle `Tirer` avec ces données, j'obtiens ce résultat"*. Un test de propriété (Histoire 4) généralise ce même comportement à *toutes* les entrées valides. Mais aucun des deux ne dit rien sur la **structure** du code : qui a le droit de dépendre de qui.

Un `Architecture (Unit) Test` fait exactement ça : il exprime une règle de conception - une frontière entre couches, un sens de dépendance, une convention de nommage - et la vérifie automatiquement, à chaque run, exactement comme n'importe quel autre test.

```text
forall (classe du Domain)
elle ne doit dépendre d'aucune classe de Service, ni de Repository
```

Tu viens d'écrire une propriété sur le *comportement* à l'Histoire 4. Une règle d'architecture est une propriété sur la *structure* : elle doit rester vraie pour toutes les classes qui existent aujourd'hui - et pour toutes celles qui seront écrites demain, longtemps après que tu aies quitté le projet.

> Prends le temps de lire [Architecture Unit Tests](https://xtrem-tdd.netlify.app/Flavours/Architecture/archunit) pour une explication plus complète du concept.

### Pourquoi une frontière Domain / Service / Repository ?
C'est le principe de l'architecture en `Onion` (ou `Clean Architecture`, ou `Hexagonal` - plusieurs noms pour la même idée) : le `Domain` forme le centre, indépendant de tout détail technique. Les couches qui l'entourent (cas d'utilisation, persistance, framework web, ...) peuvent en dépendre - jamais l'inverse. C'est la **règle de dépendance** : les couches externes dépendent des couches internes, jamais l'inverse.

> Prends le temps de lire [Clean Architecture](https://xtrem-tdd.netlify.app/Flavours/Architecture/clean-architecture) - notamment les schémas en cercles concentriques (`Onion`) et le sens des flèches de dépendance.

Sur le Bouchonnois :
- `Domain` : `Chasseur`, `Terrain`, `PartieDeChasse`, `Event`, les `Exceptions` métier - le cœur, ne doit dépendre de rien d'autre dans le projet.
- `Service` : `PartieDeChasseService` - orchestre les cas d'utilisation (`Demarrer`, `Tirer`, ...), peut dépendre du `Domain`.
- `Repository` : une interface dans le projet `Bouchonnois` (`IPartieDeChasseRepository`), et son implémentation Postgres dans le projet `Bouchonnois.Infrastructure`. L'interface est un **port**, au sens `Ports & Adapters`. Est-elle vraiment à sa place séparée du `Domain` qu'elle sert ?
- `Api` : traduit le HTTP vers les services. Elle ne devrait rien savoir de la base de données.

[`ArchUnitNET`](https://github.com/TNG/ArchUnitNET) est la librairie qui va jouer ce rôle sur notre codebase `C#` (via `TngTech.ArchUnitNET.xUnit`).

## Ta mission (partie 2) : écrire la première règle d'architecture
1. Crée un projet de tests `Bouchonnois.ArchitectureTests`, qui référence l'API, avec la dépendance `TngTech.ArchUnitNET.xUnit`. Pourquoi un projet à part, plutôt que `Bouchonnois.Tests` ?
2. Écris une classe utilitaire qui charge les assemblies de production (métier, infrastructure, API) dans une `Architecture` `ArchUnitNET`, et une extension pour lancer une règle.
3. Écris la règle *"le `Domain` ne dépend ni de `Service`, ni de l'infrastructure, ni de l'API"*. Lance-la.
4. Regarde le résultat. Est-ce celui auquel tu t'attendais, vu le `using` repéré en partie 1 ? Si non - pourquoi ? Qu'est-ce qu'`ArchUnitNET` inspecte réellement pour décider qu'une classe "dépend" d'une autre : le texte source, ou autre chose ?
5. Prouve que ta règle sait vraiment détecter un problème (même technique que le mutant de l'Histoire 4) : ajoute *temporairement* un vrai champ de type `PartieDeChasseService` dans `PartieDeChasse`, relance la règle, lis le message d'échec, puis annule ton changement.
6. Applique la règle du `Boy Scout Rule` (Histoire 3) : supprime le `using Bouchonnois.Service;` mort de `PartieDeChasse.cs` - pas parce que la règle d'architecture l'exige, mais parce que du code mort reste du code mort.

## Ta mission (partie 3) : les ports et leurs adapters
En `Ports & Adapters`, un port (l'interface) appartient à la couche qui en a besoin pour exprimer ses règles : ici, le `Domain` lui-même. L'implémentation concrète, un *adapter*, appartient à une couche externe.

1. Déplace `IPartieDeChasseRepository` dans `Bouchonnois.Domain`.
2. Ajoute deux règles : les services ne connaissent ni l'infrastructure ni l'API, et tout ce qui réside dans `Bouchonnois.Repository` implémente le port.
3. Un collègue pressé veut compter les parties depuis un endpoint, avec trois lignes de SQL. Essaie : est-ce que ça compile, alors que l'API ne référence pas `Dapper` ? Écris la règle qui l'interdit, et vérifie qu'elle échoue sur le code de ton collègue.
4. Le compilateur interdit déjà certaines dépendances entre projets. Lesquelles ? Quelles règles n'apportent donc quelque chose qu'à l'intérieur d'un même projet ?

## Ta mission (partie 4) : des règles d'équipe
Les règles d'architecture peuvent aussi documenter des conventions :
- Une interface commence par `I`
- Une méthode `GetXxx` renvoie quelque chose. Attention à l'async : quel est l'équivalent de `void` ?
- Une méthode `IsXxx` ou `HasXxx` renvoie un `bool`
- Une méthode `SetXxx` ne renvoie rien

Lance-les. Que se passe-t-il pour celles qui portent sur des méthodes qui n'existent pas encore ? Faut-il supprimer ces règles, ou assumer ce vide ?

## Pour aller plus loin
- Repère d'autres frontières qui mériteraient une règle explicite (ex : les classes d'`Exceptions` ne devraient dépendre de rien d'autre que du strict nécessaire).
- Une règle d'architecture est une `fitness function` : elle mesure à chaque build si le système respecte encore un choix. Quelles autres qualités du Bouchonnois pourrais-tu surveiller ainsi (temps de réponse, taille du front, dépendances obsolètes...) ?

## Reflect
- Reviens au contexte du [`README`](../../README.md) : les tests passent, le coverage est bon, et personne n'ose toucher au code. Une suite 100% verte (Histoires 1 à 4) peut-elle cohabiter avec une architecture qui part en vrille ? Qu'est-ce que ça change à ta définition d'un "bon test" ?
- `Never trust a test you haven't seen fail` (Histoire 1) : as-tu vu **chacune** de tes règles échouer pour une bonne raison, avant de lui faire confiance ?
- Une règle dont l'ensemble de départ (le `Given`) est vide peut donner une fausse impression de sécurité - exactement le problème des mauvais exemples (Histoire 1) ou des générateurs trop étroits (Histoire 4). Qu'est-ce que le comportement d'`ArchUnitNET` sur les règles `Is` et `Set` (partie 4) t'apprend sur la façon dont la librairie elle-même essaie d'éviter ce piège ?

## Solution
Une fois l'histoire terminée : le code et le guide étape par étape sont dans la branche `solutions/05.le-bon-test-protege-larchitecture`, fichier `histoires/05.le-bon-test-protege-larchitecture/solution.md`.
