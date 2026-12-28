---
routeAlias: histoire-5
layout: image
image: /05.le-bon-test-protege-larchitecture/cover.webp
---

---
layout: statement
---

# J'ai déjà retrouvé un connecteur Kafka en plein cœur d'un Domain Model...

---
codeSlide: true
---

# Le Bouchonnois et ailleurs ?

<div class="text-lg space-y-2 mt-4">

- Jour 1 : une belle archi, co-construite, ultra clean
  - Le projet grossit, les devs tournent, les cas d'usage se complexifient
- Résultat : tout dépend de tout, plus personne ne mesure l'impact d'un changement

</div>

<div class="accent-badge mt-6">Coder les règles, les vérifier en continu éviterait ce genre de situation</div>

---
layout: atelier
enonce: histoires/05, partie 1
lien: 05.le-bon-test-protege-larchitecture/enonce.md#ta-mission-partie-1
---

# Un `using` qui n'a rien à faire là

```csharp
using Bouchonnois.Service;

namespace Bouchonnois.Domain
{
    public class PartieDeChasse
```

- Pourquoi personne ne l'a-t-il vu ?
- Dans quel sens les dépendances devraient-elles aller ?
- Un test des histoires 1 à 4 pourrait-il l'attraper ?

<!--
Durée indicative : 15 min
-->

---
layout: statement
---

# Comment garantir la pérennité de nos principes / guidances d'architecture ?

---
layout: section
---

# Le concept : Architecture (Unit) Tests

<div class="flex items-center gap-12">

<div class="flex-1">

Une règle de conception - une frontière entre couches, un sens de dépendance - vérifiée automatiquement, à chaque run, exactement comme n'importe quel autre test.

</div>

<a href="https://xtrem-tdd.netlify.app/Flavours/Architecture/archunit" target="_blank" class="link-preview flex-shrink-0">
  <div class="link-preview-title">Architecture Unit Tests</div>
  <div class="link-preview-url">xtrem-tdd.netlify.app/Flavours/Architecture/archunit</div>
</a>

</div>

---
layout: section
---

# Onion Architecture

<img src="/05.le-bon-test-protege-larchitecture/onion.webp" class="w-2/5 mx-auto rounded-lg" />

<div class="text-center mt-4">Le <code>Domain Model</code> au centre - les couches externes en dépendent, jamais l'inverse</div>

---
layout: section
---

# Ports & Adapters

<img src="/05.le-bon-test-protege-larchitecture/hexagonal.webp" class="w-3/5 mx-auto rounded-lg" />

<div class="text-center mt-4">Un <code>Port</code> (l'interface) appartient au <code>Domain</code> - seul un <code>Adapter</code> concret appartient à l'infrastructure</div>

<a href="https://xtrem-tdd.netlify.app/Flavours/Architecture/clean-architecture" target="_blank" class="link-preview link-preview-sm absolute top-1 right-1">
  <div class="link-preview-title">Clean Architecture</div>
  <div class="link-preview-url">xtrem-tdd.netlify.app/Flavours/Architecture/clean-architecture</div>
</a>

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# ArchUnitNET

```bash
dotnet add package TngTech.ArchUnitNET.xUnit
```

```csharp
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using static ArchUnitNET.Fluent.ArchRuleDefinition;
```

</div>

<a href="https://github.com/TNG/ArchUnitNET" target="_blank" class="link-preview flex-shrink-0">
  <div class="link-preview-title">ArchUnitNET</div>
  <div class="link-preview-url">github.com/TNG/ArchUnitNET</div>
</a>

</div>

---
codeSlide: true
---

# Une règle se lit comme une phrase

```csharp {all}
[Fact]
public void LesContrôleursNeParlentPasAuxRepositories()
    => Types().That().ResideInNamespaceMatching(@"^MaBoutique\.Controllers")
        .Should().NotDependOnAny(
            Types().That().ResideInNamespaceMatching(@"^MaBoutique\.Repositories"))
        .Because("un contrôleur passe toujours par un cas d'utilisation")
        .Check(Architecture);
```

<div class="mt-8 text-lg space-y-2">

- **Qui** est concerné : `Types().That()...`
- **Quelle règle** : `.Should()...`
- **Pourquoi** : `.Because(...)`, affiché quand la règle est violée

</div>

---
layout: atelier
enonce: histoires/05, partie 2
lien: 05.le-bon-test-protege-larchitecture/enonce.md#ta-mission-partie-2--écrire-la-première-règle-darchitecture
---

# Ta première règle

1. Crée le projet `Bouchonnois.ArchitectureTests`
2. « Le domaine ne dépend ni des services, ni de l'infrastructure, ni de l'API »
3. Lance-la. Est-ce le résultat attendu, vu le `using` ?
4. Prouve qu'elle sait échouer

<div class="accent-badge mt-6">Que regarde ArchUnitNET : ton code source, ou autre chose ?</div>

<!--
Durée indicative : 40 min

Le résultat surprend presque tout le monde. Laisser chercher 5 minutes avant d'en parler.
-->

---
layout: correction
enonce: histoires/05, partie 2
---

# Verte, malgré le `using`

```csharp {all}
[Fact]
public void LeDomaineNeDépendDeRien()
    => Types().That().Are(LeDomaine).Should()
        .NotDependOnAny(LesServices).AndShould()
        .NotDependOnAny(LInfrastructure).AndShould()
        .NotDependOnAny(LApi)
        .Vérifier();
```

ArchUnitNET lit le code **compilé** : un `using` inutilisé n'y laisse aucune trace.

Avec un vrai couplage, une propriété de type `PartieDeChasseService`, elle devient rouge :

```text
Bouchonnois.Domain.PartieDeChasse does depend on "Bouchonnois.Service.PartieDeChasseService"
```

---
layout: atelier
enonce: histoires/05, partie 3
lien: 05.le-bon-test-protege-larchitecture/enonce.md#ta-mission-partie-3--les-ports-et-leurs-adapters
---

# Les ports et leurs adapters

1. Déplace `IPartieDeChasseRepository` là où il doit vivre
2. Protège les services, et l'adapter Postgres
3. Un collègue pressé écrit du SQL dans un endpoint : est-ce que ça compile ?
4. Écris la règle qui l'arrête

<div class="accent-badge mt-6">Quelles frontières le compilateur garde-t-il déjà ?</div>

<!--
Durée indicative : 40 min
-->

---
layout: correction
enonce: histoires/05, partie 3
---

# L'API ne parle pas à la base

Le SQL du collègue pressé **compile** : `Dapper` et `Npgsql` arrivent dans l'API via l'infrastructure.

```csharp {all}
[Fact]
public void LApiNAccèdePasAuxDonnéesElleMême()
    => Types().That().Are(LApi).Should()
        .NotDependOnAny(LAccèsAuxDonnées)
        .Vérifier();
```

| Frontière | Protégée par |
|---|---|
| Le métier n'utilise ni l'infrastructure, ni l'API | le compilateur |
| Le domaine n'utilise pas les services | la règle : même projet |
| L'API n'utilise ni `Dapper` ni `Npgsql` | la règle : dépendance transitive |

---
layout: atelier
enonce: histoires/05, partie 4
lien: 05.le-bon-test-protege-larchitecture/enonce.md#ta-mission-partie-4--des-règles-déquipe
---

# Des règles d'équipe

- Une interface commence par `I`
- `GetXxx` renvoie quelque chose, `SetXxx` ne renvoie rien
- `IsXxx` et `HasXxx` renvoient un `bool`

Que se passe-t-il quand **aucune** méthode n'est concernée ?

<div class="accent-badge mt-6">Et en async, quel est l'équivalent de void ?</div>

<!--
Durée indicative : 25 min
-->

---
layout: correction
enonce: histoires/05, partie 4
---

# Le `void` de l'async, et la règle sans sujet

```csharp
public void UneMéthodeGetRenvoieQuelqueChose()
    => LesMéthodes().HaveNameMatching("^Get[A-Z]").Should()
        .NotHaveReturnType(typeof(void)).AndShould()
        .NotHaveReturnType(typeof(Task)) // le void de l'async
        .Vérifier();

// Aucune méthode Is ou Has aujourd'hui : la règle attend la première
public void UneMéthodeIsOuHasRenvoieUnBooléen()
    => LesMéthodes().HaveNameMatching("^(Is|Has)[A-Z]").Should()
        .HaveReturnType(typeof(bool))
        .WithoutRequiringPositiveResults()
        .Vérifier();
```

Sans cette dernière option, une règle qui ne concerne aucune méthode **échoue** : la librairie refuse un vert qui n'a rien vérifié.

---
layout: section
---

# Fitness functions

Une règle d'architecture en est une : un test automatique qui mesure si le système **respecte encore un choix**.

- La structure : dépendances, cycles, conventions
- Les performances : temps de réponse, taille du front
- La sécurité : dépendances vulnérables ou abandonnées

<div class="accent-badge mt-6">Ford, Parsons, Kua : Building Evolutionary Architectures</div>

---
layout: section
---

# Débrief

- As-tu vu **chacune** de tes règles échouer ?
- Laquelle protège un choix coûteux à défaire ? Laquelle est une simple préférence ?
- Quelle règle aurais-tu aimé avoir dans ton dernier projet ?
- Qui a le droit de modifier une règle, et comment ?

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-6 text-lg space-y-3">

- Un test d'architecture protège la **structure**, pas le comportement
- Une frontière tenue par le **compilateur** coûte moins cher qu'une règle
- Une règle qui ne porte sur rien est toujours vraie : il faut l'avoir vue rouge

</div>

<div class="accent-badge mt-10">Le bon test protège l'architecture, longtemps après le départ de ses auteurs</div>
