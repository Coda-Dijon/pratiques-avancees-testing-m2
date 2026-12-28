---
routeAlias: histoire-3
layout: image
image: /03.le-bon-test-ne-secrit-pas-a-la-main/le-bon-test-ne-secrit-pas-a-la-main.webp
---

---
codeSlide: true
---

# Un test compliqué...

```csharp {all|14-17|19-20|22-23|25-26|28-29|69-75|83-105}{maxHeight:'340px'}
[Fact]
public async Task DéroulerUnePartie()
{
    var time = new DateTime(2024, 4, 25, 9, 0, 0);
    var repository = new PartieDeChasseRepositoryForTests();
    var service = new PartieDeChasseService(repository, () => time);
    var chasseurs = new List<(string, int)>
    {
        ("Dédé", 20),
        ("Bernard", 8),
        ("Robert", 12)
    };
    var terrainDeChasse = ("Pitibon sur Sauldre", 4);
    var id = await service.Demarrer(
        terrainDeChasse,
        chasseurs
    );

    time = time.Add(TimeSpan.FromMinutes(10));
    await service.Tirer(id, "Dédé");

    time = time.Add(TimeSpan.FromMinutes(30));
    await service.TirerSurUneGalinette(id, "Robert");

    time = time.Add(TimeSpan.FromMinutes(20));
    await service.PrendreLapéro(id);

    time = time.Add(TimeSpan.FromHours(1));
    await service.ReprendreLaPartie(id);

    time = time.Add(TimeSpan.FromMinutes(2));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromMinutes(1));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromMinutes(1));
    await service.TirerSurUneGalinette(id, "Dédé");

    time = time.Add(TimeSpan.FromMinutes(26));
    await service.TirerSurUneGalinette(id, "Robert");

    time = time.Add(TimeSpan.FromMinutes(10));
    await service.PrendreLapéro(id);

    time = time.Add(TimeSpan.FromMinutes(170));
    await service.ReprendreLaPartie(id);

    time = time.Add(TimeSpan.FromMinutes(11));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromSeconds(1));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromSeconds(1));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromSeconds(1));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromSeconds(1));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromSeconds(1));
    await service.Tirer(id, "Bernard");

    time = time.Add(TimeSpan.FromSeconds(1));

    try
    {
        await service.Tirer(id, "Bernard");
    }
    catch (TasPlusDeBallesMonVieuxChasseALaMain)
    {
    }

    time = time.Add(TimeSpan.FromMinutes(19));
    await service.TirerSurUneGalinette(id, "Robert");

    time = time.Add(TimeSpan.FromMinutes(30));
    await service.TerminerLaPartie(id);

    Check.That(await service.ConsulterStatus(id))
        .IsEqualTo(
            @"15:30 - La partie de chasse est terminée, vainqueur : Robert - 3 galinettes
15:00 - Robert tire sur une galinette
14:41 - Bernard tire -> T'as plus de balles mon vieux, chasse à la main
14:41 - Bernard tire
14:41 - Bernard tire
14:41 - Bernard tire
14:41 - Bernard tire
14:41 - Bernard tire
14:41 - Bernard tire
14:30 - Reprise de la chasse
11:40 - Petit apéro
11:30 - Robert tire sur une galinette
11:04 - Dédé tire sur une galinette
11:03 - Bernard tire
11:02 - Bernard tire
11:00 - Reprise de la chasse
10:00 - Petit apéro
09:40 - Robert tire sur une galinette
09:10 - Dédé tire
09:00 - La partie de chasse commence à Pitibon sur Sauldre avec Dédé (20 balles), Bernard (8 balles), Robert (12 balles)"
        );
}
```

<div class="mt-6 text-lg">Une seule assertion, mais qui vérifie l'intégralité de l'historique produit par 19 actions.</div>

---
layout: atelier
enonce: histoires/03, partie 1
lien: 03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md#ta-mission-partie-1
---

# D'où vient cette chaîne ?

- Écris à la main les 3 premières lignes attendues, horodatages compris, **sans lancer le test**
- Si `Chasseur` gagne un champ demain, combien de lignes de test faut-il modifier ?
- Quelle assertion métier de l'histoire 2 pourrait vérifier ces 20 lignes ?

<!--
Durée indicative : 15 min
-->

---
layout: section
---

<div class="text-lg space-y-4 max-w-3xl">

Cette chaîne n'a pas été écrite, elle a été **capturée** - exécutée une fois, puis recopiée telle quelle dans le test.

</div>

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# Le concept : Approval Testing

Au lieu d'écrire la valeur attendue à la main, on **capture** la sortie réelle du code dans un fichier de référence, et on laisse un outil comparer, à chaque exécution, la sortie du jour à ce fichier.

</div>

<a href="https://github.com/ythirion/approval-testing-kata#2-approval-testing" target="_blank" class="link-preview flex-shrink-0 w-72">
  <div class="link-preview-title">Approval Testing</div>
  <div class="link-preview-url">github.com/ythirion/approval-testing-kata</div>
</a>

</div>

---
layout: section
---

# Le cycle capture / approuve / compare

<div class="text-lg space-y-3 mt-4">

- Pas de "fichier de référence" : le test échoue, on nous montre la sortie produite
- On la relit, on l'**approuve**
- Exécutions suivantes : identique 🟢, différent 🔴 (avec un diff sous les yeux)

</div>

---
layout: statement
---

# Un air de déjà-vu : le `Golden Master`

<div class="accent-badge mt-6">Michael Feathers - Working Effectively with Legacy Code</div>

---
layout: section
---

<div class="text-lg space-y-4 max-w-3xl">

Face à du code existant, sans spec fiable, dont personne ne sait exactement ce qu'il est censé faire : on ne *devine* pas le comportement attendu, on **capture** le comportement actuel, tel quel.

<div class="accent-badge mt-4">

Un système développé par `Toshiba`, une `dette technique` jamais expliquée...

</div>

Ça te rappelle quelque chose ?

</div>

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# Verify

```bash
dotnet add package Verify.xUnit
```

```csharp
global using VerifyTests;
global using static VerifyXunit.Verifier;
```

</div>

<a href="https://github.com/VerifyTests/Verify" target="_blank" class="link-preview flex-shrink-0 w-72">
  <div class="link-preview-title">Verify</div>
  <div class="link-preview-url">github.com/VerifyTests/Verify</div>
</a>

</div>

---
codeSlide: true
---

# `ScenarioTests`, version approuvée

```csharp {all|17}{maxHeight:'360px'}
[Fact]
public async Task DéroulerUnePartie()
{
    var time = new DateTime(2024, 4, 25, 9, 0, 0);
    var repository = new PartieDeChasseRepositoryForTests();
    var service = new PartieDeChasseService(repository, () => time);
    var chasseurs = new List<(string, int)> { ("Dédé", 20), ("Bernard", 8), ("Robert", 12) };
    var id = await service.Demarrer(("Pitibon sur Sauldre", 4), chasseurs);

    time = time.Add(TimeSpan.FromMinutes(10));
    await service.Tirer(id, "Dédé");
    // ... les 17 autres actions du scénario, inchangées ...
    time = time.Add(TimeSpan.FromMinutes(30));
    await service.TerminerLaPartie(id);

    // La chaîne recopiée à la main disparaît
    await Verify(await service.ConsulterStatus(id));
}
```

<!--
Démo, 10 min :
1. Premier lancement : rouge, l'outil montre la sortie produite
2. La relire avec le groupe, puis l'approuver
3. Modifier le `.verified.txt` à la main : rouge, avec le diff
-->

---
layout: section
---

# Vérifier que le test peut échouer

On modifie le fichier `.verified.txt` à la main et on relance.

<div class="flex flex-col items-center gap-3 my-4">
  <img src="/03.le-bon-test-ne-secrit-pas-a-la-main/compare-files.webp" class="w-3/5 rounded-lg" />
</div>

<div class="accent-badge">Never trust a test you haven't seen fail - Approval Test ou pas</div>

---
layout: atelier
enonce: histoires/03, partie 2
lien: 03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md#ta-mission-partie-2--approuver-ce-qui-mérite-de-lêtre
---

# Approuver ce qui mérite de l'être

1. `AvecPlusieursChasseurs`, puis `ConsulterStatus`, puis `ScenarioTests`
2. Observe ce que `Verify` fait des `Guid` et des dates
3. Casse chaque test avant de lui faire confiance
4. Ajoute `*.received.*` au `.gitignore`

<div class="accent-badge mt-6">Relire avant d'approuver, toujours</div>

<!--
Durée indicative : 30 min
-->

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# `Boy Scout Rule`

Le test est fiable - mais pas très lisible : duplication, `try / catch` vide, méthode de plus de 80 lignes.

</div>

<img src="/03.le-bon-test-ne-secrit-pas-a-la-main/boy-scout-rule.webp" class="w-2/5 flex-shrink-0 rounded-lg object-contain" />

</div>

---
layout: correction
enonce: histoires/03, partie 2
---

# Ce que `Verify` a approuvé

```csharp
await PartieDeChasseService.Demarrer(command.Terrain, command.Chasseurs);

await Verify(Repository.SavedPartieDeChasse()).DontScrubDateTimes();
```

```text {all|2|7}
{
  Id: Guid_1,
  Chasseurs: [ ... ],
  Terrain: { Nom: Pitibon sur Sauldre, NbGalinettes: 3 },
  Events: [
    {
      Date: 2024-06-06 14:50:45 Utc,
      Message: La partie de chasse commence à Pitibon sur Sauldre avec Dédé (20 balles), ...
```

- `Guid_1` : la valeur change à chaque lancement, `Verify` la remplace
- La date, elle, est figée par le test : `DontScrubDateTimes` la garde sous contrôle

<!--
Extrait condensé du fichier `AvecPlusieursChasseurs.verified.txt`.
-->

---
layout: statement
---

# Et si on capturait du code qu'on ne comprend pas encore ?

---
codeSlide: true
---

# Toutes les combinaisons, d'un coup

`Combination()` vient de `Verify` : on lui donne des **valeurs** pour chaque paramètre, elle appelle le code avec **tous les croisements** possibles.

```csharp {all|4|5-7|3}
[Fact]
public Task PrixDuPermis()
    => Combination(captureExceptions: true).Verify(
        (âge, région, premierPermis) => Tarif.Calculer(âge, région, premierPermis),
        [15, 16, 17, 18, 65],
        ["Sologne", "Bourgogne"],
        [true, false]);
```

<div class="mt-4 space-y-1">

1. **Le code à exécuter** : une lambda, avec un paramètre par liste
2. **Les valeurs** : une liste par paramètre, dans le même ordre
3. `captureExceptions` : un refus est un résultat comme un autre, on le garde

</div>

<div class="accent-badge mt-4">5 × 2 × 2 = 20 cas, une ligne chacun, dans un seul fichier à relire</div>

<!--
Choisir les valeurs aux frontières, pas au hasard : 15, 16, 17 et 18 ans plutôt que 20, 30 et 40.
-->

---
layout: atelier
enonce: histoires/03, partie 3
lien: 03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md#ta-mission-partie-3--capturer-avant-de-toucher
---

# Capturer avant de toucher

1. Qu'est-ce qui change le comportement de `Tirer` et `TirerSurUneGalinette` ?
2. Écris un `Golden Master` avec **toutes** les combinaisons
3. Capture l'exception **et** ce qui a été sauvegardé
4. Fais de même pour l'apéro, la reprise et la fin de partie

<div class="accent-badge mt-4">Au moins deux lignes devraient te surprendre</div>

<!--
Durée indicative : 35 min

Ne pas dévoiler les lignes surprenantes. Demander : « lis-moi la ligne 1 de chaque fichier ».
Mise en commun de 5 min avant la partie 4 : corrige-t-on, ou approuve-t-on ?
-->

---
layout: correction
enonce: histoires/03, partie 3
---

# 32 cas, et deux surprises

```csharp {all}
[Fact]
public Task TirerSurUneGalinette()
    => Combination().Verify(
        (situation, galinettes, balles, chasseur) => Exécuter(
            situation, galinettes, balles, (service, id) => service.TirerSurUneGalinette(id, chasseur)),
        Situations, Galinettes, Balles, QuiTire);
```

`TerminerLaPartie` a oublié de vérifier que la partie existe : l'API répond 500

```text
Partie inconnue: NullReferenceException | rien n'est sauvegardé
```

Sur un terrain vide, on ne regarde plus si c'est l'apéro, et rien n'est tracé

```text
Apéro, 0, 8, Bernard: TasTropPicoléMonVieuxTasRienTouché | rien n'est sauvegardé
```

<!--
Ces deux cas étaient là avec 100 % de couverture et 100 % de mutants tués : aucun des deux outils ne voit du code manquant.
On approuve quand même, puis on corrige dans un commit à part.
-->

---
layout: section
---

# Refactorer n'est pas corriger

- **Refactorer** : la structure change, le comportement non. Aucun `.verified.txt` ne bouge
- **Corriger** : le comportement change, exprès. Le diff du `.verified.txt` montre exactement quoi

<div class="accent-badge mt-8">Jamais les deux dans le même commit</div>

---
codeSlide: true
---

# Les clauses de garde

<div class="grid grid-cols-2 gap-8 mt-6">

<div>

```csharp
if (âge >= 16)
{
    if (aLePermis)
    {
        return Chasser();
    }
    else
    {
        throw new PasDePermis();
    }
}
else
{
    throw new TropJeune();
}
```

</div>

<div v-click>

```csharp
if (âge < 16)
{
    throw new TropJeune();
}

if (!aLePermis)
{
    throw new PasDePermis();
}

return Chasser();
```

<div class="mt-6">

Les refus d'abord, le cas normal à la fin, sans imbrication

</div>

</div>

</div>

---
layout: atelier
enonce: histoires/03, partie 4
lien: 03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md#ta-mission-partie-4--refactorer-sous-protection
---

# Refactorer sous protection

1. Inverse les conditions **une par une**, relance les tests à chaque pas
2. Élimine la duplication entre `Tirer` et `TirerSurUneGalinette`
3. Commite
4. Puis corrige l'une des surprises, dans un commit à part

<div class="accent-badge mt-6">Un fichier approuvé bouge pendant le refactoring ? On annule</div>

<!--
Durée indicative : 35 min
-->

---
layout: correction
enonce: histoires/03, partie 4
---

# Refactorer, puis corriger

```csharp
var partieDeChasse = await _repository.GetById(id);

if (partieDeChasse == null)
{
    throw new LaPartieDeChasseNexistePas();
}

var chasseurQuiTire = await ChasseurQuiPeutTirer(partieDeChasse, chasseur, "tire");

chasseurQuiTire.BallesRestantes--;
partieDeChasse.Events.Add(new Event(_timeProvider(), $"{chasseur} tire"));

await _repository.Save(partieDeChasse);
```

Aucun fichier approuvé n'a bougé. Puis, dans un commit à part :

```diff
- Partie inconnue: NullReferenceException | rien n'est sauvegardé
+ Partie inconnue: LaPartieDeChasseNexistePas | rien n'est sauvegardé
```

---
layout: atelier
enonce: histoires/03, partie 5
lien: 03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md#ta-mission-partie-5--un-chasseur-rejoint-la-partie
---

# Un chasseur rejoint la partie

> Raymond arrive en retard. La partie a commencé, il veut la rejoindre avec ses 6 balles.

- Au moins une balle, et pas deux fois le même chasseur
- Jamais pendant l'apéro, ni quand la partie est terminée
- Le journal en garde la trace

<div class="accent-badge mt-4">En TDD dans le métier, puis l'API, puis le front</div>

<!--
Durée indicative : 40 min

Si le temps manque, s'arrêter à l'API : le front est la première partie à couper.
-->

---
layout: correction
enonce: histoires/03, partie 5
---

# Raymond, avec des assertions métier

```csharp {all}
[Fact]
public async Task QuandLaPartieEstEnCours()
{
    var partieDeChasse = AvecUnePartieDeChasseExistante(
        UnePartieDeChasseDuBouchonnois()
            .SurUnTerrainRicheEnGalinettes()
            .Avec(Dédé(), Bernard())
    );

    await PartieDeChasseService.RejoindreLaPartie(partieDeChasse.Id, Raymond, 6);

    Repository.SavedPartieDeChasse()!
        .ContientLeChasseurAvec(Raymond, ballesRestantes: 6, galinettes: 0)
        .ContientLeChasseurAvec(Chasseurs.Dédé, ballesRestantes: 20, galinettes: 0)
        .ContientLeChasseurAvec(Chasseurs.Bernard, ballesRestantes: 8, galinettes: 0)
        .AÉmisLÉvénement(Now, "Raymond rejoint la partie avec 6 balles");
}
```

<div class="accent-badge mt-4">Peu de faits, tous nommables : pas besoin d'Approval Test</div>

---
layout: section
---

# Débrief

- Combien de temps aurait pris « rejoindre une partie » avant le refactoring ?
- Pour cette fonctionnalité : assertion métier ou `Approval Test` ? Pourquoi ?
- Comment éviter qu'une équipe approuve sans relire ?
- Dans un de tes projets, quel code mériterait un `Golden Master` avant qu'on y touche ?

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-6 text-lg">

| Ce que je vérifie | Ce que je choisis |
|---|---|
| Quelques faits que je sais nommer | Une **assertion métier** |
| Toute une structure, ou une longue trace | Un **Approval Test** |
| Du code que je dois modifier sans le comprendre | Un **Golden Master**, avant d'y toucher |

</div>

<div class="accent-badge mt-10">Accorder la même importance à nos tests qu'à notre code de production</div>
