---
routeAlias: histoire-1
layout: image
image: /01.le-bon-test-ne-ment-pas/tests-dont-lie.webp
---

---
layout: atelier
enonce: histoires/01, partie 1
lien: 01.le-bon-test-ne-ment-pas/enonce.md#ta-mission-partie-1
---

# Un test, en apparence propre

Lis le test `AvecUnChasseurAyantDesBallesEtAssezDeGalinettesSurLeTerrain` et le code qu'il exerce.

- Liste **tout** ce qu'il vérifie
- Le code de production fait 4 choses. Combien sont vérifiées ?

<div class="accent-badge mt-6">Note tes réponses : on les compare à celles d'un outil</div>

<!--
Durée indicative : 15 min
-->

---
codeSlide: true
---

# Le code de production

```csharp
chasseurQuiTire.BallesRestantes--;
chasseurQuiTire.NbGalinettes++;
partieDeChasse.Terrain.NbGalinettes--;
partieDeChasse.Events.Add(new Event(_timeProvider(), $"{chasseur} tire sur une galinette"));
```

<div class="mt-8 text-lg" v-click>

Ce système répond d'abord à une **exigence de traçabilité** : si un randonneur se fait tirer dessus, on doit pouvoir **retracer les événements**.

</div>

<div class="accent-badge mt-8" v-click>Et si on supprimait la dernière ligne ?</div>

<!--
Démo : commenter la ligne `Events.Add`, relancer les tests. Tout reste vert.
-->

---
layout: section
---

<div class="flex flex-col items-center gap-6 text-center">

# Quoi ?! 

Mais on a 100% de code coverage...

<div class="accent-badge">100% coverage sur tous les fichiers</div>

</div>

---
codeSlide: true
---

# Code Coverage

> La couverture de code mesure quelle portion du code source est **exécutée** par la suite de tests.

```
Code Coverage (%) = ( Lignes exécutées par les tests / Lignes exécutables totales ) × 100
```

<div class="mt-6 space-y-2 text-lg">

- Une couverture **faible** (ex : 10%) prouve qu'on ne teste pas assez ✅
- Une couverture **élevée** (même 100%) ne prouve **pas** qu'on a de bons tests ❌

</div>

---
codeSlide: true
---

# Branch Coverage

La couverture de branches se concentre sur les structures de contrôle (`if`, `switch`) : combien de chemins sont traversés par au moins un test.

```
Branch Coverage (%) = ( Branches exécutées par au moins un test / Nombre total de branches ) × 100
```

```java
// 2 chemins possibles : length > 5 et length <= 5
// Un test sur un seul chemin = 50% de branch coverage
public static boolean isLong(String s) {
    return s.length() > 5;
}
```

<div class="mt-4 text-lg">1 test (<code>isLong("hello") == false</code>) → 100% de <strong>Code Coverage</strong>, seulement 50% de <strong>Branch Coverage</strong>.</div>

---
layout: statement
---

# Code Coverage : bon indicateur négatif, mauvais indicateur positif

<div class="accent-badge mt-6">Le coverage ne dit jamais si ce que tu as testé est bien testé</div>

---
codeSlide: true
---

<div class="flex items-center gap-12">

<div class="flex-1">

# Le Mutation Testing à la rescousse ?

Introduire volontairement un petit bug (un `mutant`) dans le code de production, puis relancer les tests.

```
Mutation Score (%) = ( Mutants tués / Mutants générés ) × 100
```

<div class="mt-6 space-y-2 text-lg">

- Un test échoue → le mutant est **tué** → le comportement est réellement vérifié
- Tous les tests passent → le mutant **survit** → aucun test ne vérifie ce comportement

</div>

</div>

<img src="/01.le-bon-test-ne-ment-pas/mutant.webp" class="w-56 flex-shrink-0 rounded-lg" />

</div>

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# Stryker : trouve des mutants pour nous

```bash
dotnet tool install -g dotnet-stryker
```

```bash
cd src/back/Bouchonnois.Tests
dotnet stryker --open-report
```

<div class="accent-badge mt-6">Depuis ce dossier, pas depuis src/back/</div>

</div>

<div class="flex flex-col items-center gap-4 flex-shrink-0 w-72">

<img src="/01.le-bon-test-ne-ment-pas/stryker.webp" class="w-full rounded-lg" />

<a href="https://stryker-mutator.io/docs/stryker-net/introduction/" target="_blank" class="link-preview w-full">
  <div class="link-preview-title">Stryker.NET</div>
  <div class="link-preview-url">stryker-mutator.io/docs/stryker-net</div>
</a>

</div>

</div>

<!--
Lancé depuis `src/back/`, Stryker ajoute les tests d'intégration : un Postgres par mutant, l'analyse n'en finit plus.
Depuis `src/back/Bouchonnois.Tests` : environ une minute.
-->

---
layout: section
---

# Exemples de Mutators

<div class="flex flex-row items-center justify-center gap-4">
  <img src="/01.le-bon-test-ne-ment-pas/arithmetic-mutators.webp" class="w-1/3 rounded-lg" />
  <img src="/01.le-bon-test-ne-ment-pas/logical-mutators.webp" class="w-1/3 rounded-lg" />
  <img src="/01.le-bon-test-ne-ment-pas/removal-mutators.webp" class="w-1/3 rounded-lg" />
</div>

<a href="https://stryker-mutator.io/docs/stryker-net/mutations/" target="_blank" class="link-preview link-preview-sm mt-6 mx-auto w-fit">
  <div class="link-preview-title">Mutators</div>
  <div class="link-preview-url">stryker-mutator.io/docs/stryker-net/mutations</div>
</a>

---
layout: section
---

# Rapport de mutation

<img src="/01.le-bon-test-ne-ment-pas/sample-report.webp" class="mx-auto rounded-lg" />

---
codeSlide: true
---

# Comment tuer un mutant ?

<div class="flex gap-6 items-start">

<div class="w-2/3" style="--slidev-code-font-size: 0.62rem; --slidev-code-line-height: 1.45;">

```csharp {all|4,14|19|20-24}
[Fact]
public void EchoueAvecUnChasseurNayantPlusDeBalles()
{
    var now = new DateTime(2024, 6, 6, 14, 50, 45);
    var id = Guid.NewGuid();
    var repository = new PartieDeChasseRepositoryForTests();
    repository.Add(new PartieDeChasse(id,
        new Terrain("Pitibon sur Sauldre") { NbGalinettes = 3 },
        [
            new("Dédé") { BallesRestantes = 20 },
            new("Bernard") { BallesRestantes = 0 },
            new("Robert") { BallesRestantes = 12 }
        ]));
    var service = new PartieDeChasseService(repository, () => now);
    var tirerSansBalle = () => service.TirerSurUneGalinette(id, "Bernard");

    Check.ThatCode(tirerSansBalle).Throws<TasPlusDeBallesMonVieuxChasseALaMain>();

    var events = repository.SavedPartieDeChasse()!.Events;
    Check.That(events).HasSize(1);
    Check.That(events[0])
        .IsEqualTo(new Event(now,
            "Bernard veut tirer sur une galinette -> " +
            "T'as plus de balles mon vieux, chasse à la main"));
}
```

</div>

<div class="flex-1 space-y-4">

<div v-click="1">

**1. Figer le temps** : `() => now` plutôt que `() => DateTime.Now`, pour pouvoir comparer un `Event`

</div>

<div v-click="2">

**2. Relire la partie sauvegardée** : si `_repository.Save` disparaît, plus de partie à relire

</div>

<div v-click="3">

**3. Vérifier l'événement émis** : s'il disparaît ou change de message, le test échoue

</div>

<div v-click="4" class="accent-badge">On relance Stryker : le mutant est tué</div>

</div>

</div>

---
layout: atelier
enonce: histoires/01, partie 2
lien: 01.le-bon-test-ne-ment-pas/enonce.md#ta-mission-partie-2--la-chasse-aux-mutants
---

# La chasse aux mutants

1. Lance `Stryker`, note ton score de départ
2. Compare les survivants avec ta liste de la partie 1
3. Tue un premier mutant, relance, puis passe aux tests voisins

<div class="accent-badge mt-6">Objectif : au moins 90 %</div>

<!--
Durée indicative : 1 h 10

- À 20 min : un survivant de chaque type présenté au tableau (String, Statement, Linq).
- Certains mutants signalent du code inutile : la bonne réponse n'est pas toujours un test de plus.
- Relancer Stryker à chaque test est trop lent : corriger par lots de quelques mutants.
-->

---
layout: image
image: /01.le-bon-test-ne-ment-pas/a-few-minutes-later.webp
---

---
layout: correction
enonce: histoires/01, partie 2
---

# Trois survivants, deux réponses

**Un test à compléter** : personne ne vérifiait le message

```diff
- Check.ThatCode(chasseurInconnuVeutTirer).Throws<ChasseurInconnu>();
+ Check.ThatCode(chasseurInconnuVeutTirer)
+     .Throws<ChasseurInconnu>()
+     .WithMessage("Chasseur inconnu Chasseur inconnu");
```

**Du code à supprimer** : le muter ne change rien, car il ne sert à rien

```diff
- { Events = [] };          // le constructeur le fait déjà
- var result = "";          // toujours remplacée ensuite
+ string result;
```

<div class="accent-badge mt-4">De 78 % à 100 % de mutants tués</div>

---
layout: atelier
enonce: histoires/01, partie 3
lien: 01.le-bon-test-ne-ment-pas/enonce.md#ta-mission-partie-3--le-test-qui-nattend-pas
---

# Rouge ou vert ?

```csharp {all}
[Fact]
public void TirerSurUnePartieInconnue()
{
    var service = new PartieDeChasseService(new PartieDeChasseRepositoryForTests(), () => DateTime.Now);

    service.Tirer(Guid.NewGuid(), "Bernard");
}
```

`Tirer` sur une partie inconnue lève `LaPartieDeChasseNexistePas`

<div class="accent-badge mt-4">Vote à main levée, puis on lance</div>

<!--
Durée indicative : 20 min
-->

---
layout: correction
enonce: histoires/01, partie 3
---

# Vert ! Personne n'attend la `Task`

```diff
- service.Tirer(Guid.NewGuid(), "Bernard");
+ Check.ThatCode(() => service.Tirer(Guid.NewGuid(), "Bernard"))
+     .Throws<LaPartieDeChasseNexistePas>();
```

`Tirer` renvoie une `Task` en échec que personne n'observe : le test se termine, sans erreur.

Avec `Microsoft.VisualStudio.Threading.Analyzers`, l'oubli ne compile plus :

```text
error VSTHRD110: Observe the awaitable result of this method call by awaiting it,
assigning to a variable, or passing it to another method
```

<div class="accent-badge mt-4">Le feedback le moins cher : celui du compilateur</div>

---
layout: section
---

# Débrief

- Quel mutant t'a le plus surpris ?
- As-tu supprimé du code plutôt que d'ajouter un test ?
- Pour l'`await` oublié : qui doit le repérer ? Toi, la relecture, un mutant, le compilateur ?
- Un score de 100 %, est-ce un objectif raisonnable sur ton projet ?

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="grid grid-cols-2 gap-8 mt-4">

<div>

### Code Coverage
Métrique **quantitative**

Combien de lignes/branches sont *exécutées* par les tests

</div>

<div>

### Mutation Testing
Métrique **qualitative**

En quoi ce qui est exécuté est réellement *vérifié* par les tests

</div>

</div>

<div class="mt-8 text-lg space-y-2">

- Permet de jauger la **qualité** de nos tests
- Permet aussi d'identifier des **cas limites** auxquels on n'avait pas pensé

</div>

<div class="accent-badge mt-6">Lent à exécuter</div>
