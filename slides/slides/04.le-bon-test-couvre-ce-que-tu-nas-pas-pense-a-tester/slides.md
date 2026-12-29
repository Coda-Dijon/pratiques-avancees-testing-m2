---
routeAlias: histoire-4
layout: image
image: /04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/le-bon-test-couvre-ce-que-tu-nas-pas-imagine.webp
---

---
codeSlide: true
---

# Un exemple, c'est un point. La règle, c'est une droite.

```csharp {all}
[Fact]
public async Task AvecPlusieursChasseurs()
{
    var command = DémarrerUnePartieDeChasse()
        .Avec((Chasseurs.Dédé, 20), (Chasseurs.Bernard, 8), (Chasseurs.Robert, 12))
        .SurUnTerrainRicheEnGalinettes(3);

    await PartieDeChasseService.Demarrer(command.Terrain, command.Chasseurs);

    await Verify(Repository.SavedPartieDeChasse())
        .DontScrubDateTimes();
}
```

<div class="mt-6 text-lg">3 chasseurs nommés, un terrain à 3 galinettes.</div>

<div class="accent-badge mt-6" v-click="1">Est-ce que ce sont ces valeurs précises qui comptent OU une règle plus générale qu'elles illustrent ?</div>

---
layout: statement
---

# Un seul test avec des exemples fixes ne peut te dire que : "ça marche pour ces valeurs-là"

---
layout: atelier
enonce: histoires/04, partie 1
lien: 04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md#ta-mission-partie-1
---

# De l'exemple à la règle

Prends 2 ou 3 tests heureux. Pour chacun :

- Quelles valeurs comptent vraiment ? Lesquelles veulent dire « n'importe quelle valeur valide » ?
- Écris la règle, en commençant par **« Quel que soit... »**
- Qu'est-ce qui rendrait une valeur invalide ?

<!--
Durée indicative : 15 min
-->

---
layout: correction
enonce: histoires/04, partie 1
---

# Des exemples aux règles

| L'exemple | La règle |
|---|---|
| Dédé, Bernard et Robert, 3 galinettes | **Quel que soit** le terrain avec des galinettes et le groupe de chasseurs armés, la partie démarre |
| Bernard passe de 8 à 7 balles | **Quel que soit** le nombre de balles de départ, tirer en retire exactement une |
| Un chasseur à 0 balle | **Quel que soit** le groupe, un seul chasseur sans balle suffit à empêcher le départ |

<div class="accent-badge mt-8">Le prénom de Bernard n'a jamais compté</div>

---
layout: section
---

<div class="relative mx-auto bg-white rounded-xl text-[#1b3b32]" style="width: 640px; height: 360px; font-family: Quicksand, sans-serif;">
  <div class="absolute flex items-center gap-1 rounded-lg overflow-hidden pr-2" style="top: 18px; right: 40px; height: 56px; background: #456a91;">
    <img src="/04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/pbt-logo.png" style="height: 56px;" />
    <span class="text-white font-bold text-sm">PBT</span>
  </div>
  <!-- axes -->
  <div class="absolute bg-[#1b3b32]" style="left: 70px; top: 16px; width: 2px; height: 290px;"></div>
  <div class="absolute" style="left: 65px; top: 8px; border-left: 6px solid transparent; border-right: 6px solid transparent; border-bottom: 10px solid #1b3b32;"></div>
  <div class="absolute bg-[#1b3b32]" style="left: 70px; top: 304px; width: 540px; height: 2px;"></div>
  <div class="absolute" style="left: 606px; top: 299px; border-top: 6px solid transparent; border-bottom: 6px solid transparent; border-left: 10px solid #1b3b32;"></div>
  <!-- libellés des axes -->
  <div class="absolute text-xs font-bold" style="left: 12px; top: 20px;">Complet</div>
  <div class="absolute text-xs font-bold" style="left: 12px; top: 290px;">Partiel</div>
  <div class="absolute text-xs font-bold text-center" style="left: -95px; top: 150px; width: 250px; transform: rotate(-90deg);">Nombre d'entrées possibles couvertes</div>
  <div class="absolute text-xs font-bold" style="left: 80px; top: 312px;">Faible</div>
  <div class="absolute text-xs font-bold" style="left: 560px; top: 312px;">Élevée</div>
  <div class="absolute text-sm font-bold text-center" style="left: 70px; top: 330px; width: 540px;">Conformité métier</div>
  <!-- quadrants -->
  <div class="absolute rounded-md p-3" style="left: 80px; top: 18px; width: 260px; height: 96px; background: #fde9b8; border: 2px solid #f2c14e;">
    <div class="font-bold text-lg">Aléatoire</div>
    <div class="text-xs mt-1">- Fuzzing<br/>- Monkey testing</div>
  </div>
  <div class="absolute rounded-md p-3 flex flex-col justify-between" style="left: 80px; top: 122px; width: 260px; height: 174px; background: #d5e8d4; border: 2px solid #5f9a5c;">
    <div>
      <div class="font-bold text-lg">Analyse statique</div>
      <div class="text-xs mt-1">- Fuites mémoire<br/>- Mémoire non initialisée<br/>- Conversions dangereuses</div>
    </div>
    <div class="text-xs">- Compilation<br/>- Variables inutilisées</div>
  </div>
  <div class="absolute rounded-md p-3" style="left: 350px; top: 196px; width: 250px; height: 100px; background: #f8d8c8; border: 2px solid #dd7a4c;">
    <div class="font-bold text-lg">Basés sur des exemples</div>
    <div class="text-xs mt-1">- Tests unitaires<br/>- Tests d'UI<br/>- Tests de recette</div>
  </div>
</div>

<div class="text-center mt-4">Les tests <code>example-based</code> couvrent bien la conformité métier, mal l'espace des entrées possibles</div>

---
layout: section
---

# Le concept : Property-Based Testing

<div class="flex items-center gap-12">

<div class="flex-1">

On fixe une **règle** censée être vraie pour *toute* entrée valide, puis on laisse un framework **générer** des dizaines d'entrées aléatoires pour essayer de la mettre en défaut.

</div>

<a href="https://xtrem-tdd.netlify.app/Flavours/Testing/pbt/" target="_blank" class="link-preview flex-shrink-0">
  <div class="link-preview-title">Property-Based Testing</div>
  <div class="link-preview-url">xtrem-tdd.netlify.app/Flavours/Testing/pbt</div>
</a>

</div>

---
layout: section
---

<div class="relative mx-auto bg-white rounded-xl text-[#1b3b32]" style="width: 780px; height: 340px; font-family: Quicksand, sans-serif;">
  <!-- flèches -->
  <svg class="absolute inset-0" width="780" height="340">
    <defs>
      <marker id="pbt-arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
        <path d="M0,0 L10,5 L0,10 z" fill="context-stroke" />
      </marker>
    </defs>
    <line x1="200" y1="60" x2="262" y2="98" stroke="#1b3b32" stroke-width="2.5" marker-end="url(#pbt-arrow)" />
    <line x1="574" y1="110" x2="548" y2="110" stroke="#dd7a4c" stroke-width="2.5" marker-end="url(#pbt-arrow)" />
    <line x1="215" y1="156" x2="262" y2="156" stroke="#456a91" stroke-width="2.5" marker-end="url(#pbt-arrow)" />
    <line x1="470" y1="266" x2="470" y2="224" stroke="#5f9a5c" stroke-width="2.5" marker-end="url(#pbt-arrow)" />
  </svg>
  <!-- la propriété -->
  <div class="absolute font-mono text-lg">
    <div class="absolute flex items-center px-2 rounded whitespace-nowrap" style="left: 270px; top: 90px; height: 40px; border: 3px solid #1b3b32;"><b>pour tout</b></div>
    <div class="absolute flex items-center px-2 rounded whitespace-nowrap" style="left: 395px; top: 90px; height: 40px; border: 3px solid #dd7a4c;">(x, y, ...)</div>
    <div class="absolute flex items-center px-2 rounded whitespace-nowrap" style="left: 270px; top: 136px; width: 470px; height: 40px; border: 3px solid #456a91;"><b class="text-[#456a91]">tel que</b>&nbsp;précondition(x, y, ...)&nbsp;<b class="text-[#456a91]">est vraie</b></div>
    <div class="absolute flex items-center px-2 rounded whitespace-nowrap" style="left: 270px; top: 182px; width: 470px; height: 40px; border: 3px solid #5f9a5c;"><b class="text-[#5f9a5c]">propriété</b>&nbsp;(x, y, ...)&nbsp;<b class="text-[#5f9a5c]">est satisfaite</b></div>
  </div>
  <!-- annotations -->
  <div class="absolute text-sm font-bold" style="left: 30px; top: 42px; width: 190px;">l'exécuter plusieurs fois</div>
  <div class="absolute text-sm font-bold text-[#dd7a4c] leading-tight" style="left: 578px; top: 78px; width: 190px;">générer des entrées aléatoires<div class="text-xs font-normal">selon les générateurs définis</div></div>
  <div class="absolute text-sm font-bold text-[#456a91]" style="left: 20px; top: 140px; width: 190px;">vérifier les préconditions<div class="text-xs font-normal">Échec : pas une erreur, l'entrée est ignorée</div></div>
  <div class="absolute text-sm font-bold text-[#5f9a5c] text-center" style="left: 320px; top: 270px; width: 300px;">exécuter le prédicat<div class="text-xs font-normal">Échec : un contre-exemple, que l'on essaie de réduire (shrinking)</div></div>
</div>

---
codeSlide: true
---

# Quel genre de règle chercher ?

<div class="mt-4 text-base">

| Famille | L'idée | Un exemple |
|---|---|---|
| **Invariant** | quelque chose reste vrai après l'opération | trier une liste ne change pas sa taille |
| **Aller-retour** | l'inverse ramène au départ | compresser puis décompresser |
| **Idempotence** | recommencer ne change rien | trier une liste déjà triée |
| **Commutativité** | l'ordre ne compte pas | appliquer deux filtres |
| **Oracle** | deux implémentations sont d'accord | l'ancien code et le nouveau |

</div>

<div class="accent-badge mt-8">Dans quelle famille ranges-tu les règles que tu viens d'écrire ?</div>

---
layout: section
---

# Quelles propriétés identifier ?

<img src="/04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/demarrer-example-mapping.webp" alt="Example Mapping de Démarrer une partie de chasse : trois règles en bleu, leurs exemples en vert" class="h-80 mx-auto rounded-lg" />

<div class="accent-badge mt-5">Repars de l'Example Mapping : une règle bleue est souvent une propriété</div>

<!--
L'Example Mapping vu pendant l'exploration : on ne part pas de zéro, le métier a déjà écrit les règles.
- Carte bleue, une règle : une bonne candidate pour une propriété
- Cartes vertes, ses exemples : elles montrent ce qui varie, et les cas d'échec
- Carte rouge, une question : à poser au métier avant d'écrire la propriété
-->

---
codeSlide: true
---

# Démarrer une partie : identifier la règle

```text
forall (terrain avec des galinettes, groupe de chasseurs tous armés)
La partie de chasse doit démarrer avec succès
```

<div class="mt-6 text-lg space-y-2">

- Peu importe le nom du terrain ou des chasseurs
- Peu importe leur nombre
- Seule compte la précondition : au moins 1 galinette, au moins 1 chasseur, au moins 1 balle chacun

</div>

<div class="accent-badge mt-8">Les trois cartes bleues sont devenues la précondition</div>

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# FsCheck

```bash
dotnet add package FsCheck.Xunit
```

```csharp
using FsCheck.Fluent;
using FsCheck.Xunit;
```

</div>

<a href="https://fscheck.github.io/FsCheck/Properties.html" target="_blank" class="link-preview flex-shrink-0">
  <div class="link-preview-title">FsCheck</div>
  <div class="link-preview-url">fscheck.github.io/FsCheck/Properties.html</div>
</a>

</div>

---
codeSlide: true
---

# Écrire une propriété : l'addition

<div class="text-lg mb-2">On annote avec <code>[Property]</code>, on retourne une <code>Property</code> - un prédicat passé à <code>.ToProperty()</code>. FsCheck génère lui-même les paramètres.</div>

```csharp {all|11-14}
// Commutativité : l'ordre des termes n'a pas d'importance -> 2 + 3 = 3 + 2
[Property]
public Property Commutativity(int x, int y) =>
    (Add(x, y) == Add(y, x)).ToProperty();

// Associativité : peu importe comment on regroupe les additions -> (x + 1) + 1 = x + 2
[Property]
public Property Associativity(int x) =>
    (Add(Add(x, 1), 1) == Add(x, 2)).ToProperty();

// Élément neutre : ajouter 0 laisse le nombre inchangé -> x + 0 = x
[Property]
public Property Identity(int x) =>
    (Add(x, 0) == x).ToProperty();
```

---
codeSlide: true
---

# Un générateur fabrique des entrées valides

```csharp {all|1-2|4-7}
private static readonly Gen<string> UnNom =
    ArbMap.Default.GeneratorFor<string>().Where(nom => !string.IsNullOrWhiteSpace(nom));

private static readonly Arbitrary<(string nom, int nbGalinettes)> TerrainRicheEnGalinettes =
    (from nom in UnNom
        from nbGalinettes in Gen.Choose(1, 1000)
        select (nom, nbGalinettes)).ToArbitrary();
```

<div class="mt-6 text-lg">

Les générateurs se composent : un nom et un nombre donnent un terrain, plusieurs chasseurs donnent un groupe.

</div>

<div class="accent-badge mt-6">La précondition vit dans le générateur, pas dans un if</div>

---
codeSlide: true
---

# Quand la propriété échoue

<div class="text-lg mt-2">« La somme d'une liste d'entiers est toujours positive » : faux, et l'outil le montre.</div>

```text
Falsifiable, after 5 tests (6 shrinks)
Replay directly at failing step with (7481038704559908613,15496113666118669039,6).
Original:
[|0; 1; -4; 0; 0|]
Shrunk:
[|-1|]
```

<div class="mt-6 text-lg space-y-2">

- **Original** : la première entrée trouvée, souvent illisible
- **Shrunk** : la plus petite qui échoue encore, celle qu'on lit en premier
- La graine (`Replay`) permet de **rejouer** exactement le même échec

</div>

<!--
Vraie sortie, sans les lignes de graine intermédiaires. Les valeurs changent à chaque lancement.
-->

---
layout: section
---

# Deux pièges

- **Recopier l'algorithme** dans la propriété : on compare le code à lui-même
- **Filtrer après coup** avec `if (invalide) return;` : on croit tester 100 cas, on en teste 12

<div class="accent-badge mt-8">Et toujours : la voir échouer au moins une fois</div>

---
layout: atelier
enonce: histoires/04, partie 2
lien: 04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md#ta-mission-partie-2--écrire-tes-premières-propriétés
---

# Tes premières propriétés

1. `Demarrer` : un terrain avec des galinettes, des chasseurs armés, la partie démarre toujours
2. `Tirer` : il manque exactement une balle, quel que soit le nombre de départ
3. Casse le code (`-= 2`) et lis le contre-exemple

En async, une propriété renvoie un `Task<bool>`

<!--
Durée indicative : 40 min

`FsCheck` et `NFluent` ont tous les deux une classe `Check` : ajouter `using Check = NFluent.Check;` en cas d'ambiguïté.
-->

---
layout: correction
enonce: histoires/04, partie 2
---

# Tirer retire exactement une balle

```csharp {all}
[Property]
public async Task<bool> RetireExactementUneBalle(NonEmptyString nom, PositiveInt ballesInitiales)
{
    var partieDeChasse = AvecUnePartieDeChasseExistante(
        UnePartieDeChasseDuBouchonnois()
            .SurUnTerrainRicheEnGalinettes()
            .Avec(UnChasseurArmé(nom.Get, ballesInitiales.Get)));

    await PartieDeChasseService.Tirer(partieDeChasse.Id, nom.Get);

    return Repository.SavedPartieDeChasse()!.Chasseurs.Single().BallesRestantes == ballesInitiales.Get - 1;
}
```

Avec `BallesRestantes -= 2`, le contre-exemple est réduit au plus simple :

```text
Falsifiable, after 1 test (1 shrink)
Shrunk:
(NonEmptyString "a", PositiveInt 1)
```

---
codeSlide: true
---

# Le shrinker : simplifier l'échec

Une fonction qui reçoit une valeur et en propose de **plus simples**. FsCheck garde celles qui échouent encore, et recommence.

```csharp {all|1|3|4-5|8}
static IEnumerable<Réservation> PlusSimples(Réservation réservation)
{
    if (réservation.Places == 1) yield break; // plus rien à simplifier
    yield return réservation with { Places = réservation.Places / 2 }; // un grand pas
    yield return réservation with { Places = réservation.Places - 1 }; // un petit pas
}

Prop.ForAll(Arb.From(uneRéservation, PlusSimples), r => r.Places < 100)
```

```text
Original: Réservation { Nom = Bernard, Places = 173 }
Shrunk:   Réservation { Nom = Bernard, Places = 100 }
```

<div class="mt-3">

- `int`, `string`, listes : fourni. Un générateur maison, avec `.ToArbitrary()` : **aucun shrinking**
- Chaque proposition reste **valide**, et toujours **plus simple** : sinon, on tourne en rond

</div>

<!--
Vraie sortie, mise en forme sur deux lignes. Sans shrinker, le même test s'arrête à la première valeur trouvée, par exemple 205.

Dérouler à l'oral : 173 échoue. 86 passe, on l'écarte ; 172 échoue, on repart de 172... jusqu'à 100, dont les propositions (50 et 99) passent toutes les deux.

Pour un groupe, la question à poser : « qu'est-ce qu'un groupe plus simple ? »
-->

---
layout: atelier
enonce: histoires/04, partie 3
lien: 04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md#ta-mission-partie-3--laisse-la-machine-chercher
---

# Laisse la machine chercher

1. Reformule les cas d'échec de `Demarrer` : quelles sont **toutes** les valeurs invalides ?
2. « Dans une partie démarrée, chaque chasseur peut tirer toutes ses balles »
3. Ajoute un `shrinker`, compare les contre-exemples
4. Relance `Stryker`

<div class="accent-badge mt-4">Un échec : bug, ou règle que personne n'avait exprimée ?</div>

<!--
Durée indicative : 45 min

Ne pas donner les bugs. Si une équipe ne trouve rien : « ton générateur est-il trop poli ? »
Mise en commun de 5 min : chaque équipe lit son plus petit contre-exemple.
-->

---
layout: correction
enonce: histoires/04, partie 3
---

# Deux bugs que personne ne cherchait

**Un chasseur à -41 balles** démarre la partie, et tire sans jamais en manquer

```diff
- if (chasseur.nbBalles == 0)
+ if (chasseur.nbBalles <= 0)
```

**Deux Raymond** : seul le premier tire, le second garde toutes ses balles

```text
Shrunk:
seq [struct ("Raymond", 5); struct ("Raymond", 5)]
TasPlusDeBallesMonVieuxChasseALaMain
```

```csharp
if (partieDeChasse.Chasseurs.DistinctBy(c => c.Nom).Count() != partieDeChasse.Chasseurs.Count)
{
    throw new ImpossibleDeDémarrerUnePartieAvecDesHomonymes();
}
```

<!--
Le second n'est pas qu'un bug : que veut-on faire de deux Raymond ? C'est une question au métier.
-->

---
layout: correction
enonce: histoires/04, partie 3
---

# La propriété mentait, elle aussi

`Stryker` trouve deux survivants, dont celui-ci :

```diff
- if (chasseur.nbBalles <= 0)
+ if (chasseur.nbBalles < 0)
```

Entre -1000 et 0, le générateur ne tirait presque jamais 0. On insiste sur la frontière :

```csharp
private static readonly Gen<int> AucunOuMoins =
    Gen.OneOf(Gen.Constant(0), Gen.Choose(-1000, -1));
```

<div class="accent-badge mt-6">Un générateur se teste, lui aussi</div>

---
layout: atelier
enonce: histoires/04, partie 4
lien: 04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md#ta-mission-partie-4--aller-retour-avec-postgres
---

# Aller-retour avec Postgres

« Sauvegarder puis relire une partie ne perd rien »

1. D'abord le mapping seul, sans base
2. Puis avec un vrai Postgres : combien de cas veux-tu générer ?
3. Pour chaque échec : peut-il arriver à un vrai utilisateur ? Où le corriger ?

<div class="accent-badge mt-4">Restreindre un générateur demande une raison, écrite à côté</div>

<!--
Durée indicative : 30 min

Docker doit tourner. Plan B : faire la partie mapping seule, puis montrer la suite sur un poste.
-->

---
layout: correction
enonce: histoires/04, partie 4
---

# Deux écarts, deux décisions

```csharp {all}
[Property(MaxTest = 50)]
public Property SauvegarderPuisRelireNePerdRien()
    => Prop.ForAll(UnePartie, async partie =>
    {
        await _repository.Save(partie);

        VérifierQueRienNeChange(partie, await _repository.GetById(partie.Id));
    });
```

<div class="grid grid-cols-2 gap-6 mt-4">

<div>

**Corrigé** : un `\0` dans un nom

```text
22021: invalid byte sequence
for encoding "UTF8": 0x00
```

Un utilisateur peut l'envoyer : l'API répond maintenant 400, plus 500

</div>

<div>

**Accepté** : la précision des dates

```text
Relue    : 21:08:14.209873
Attendue : 21:08:14.2098733
```

Personne ne départage deux tirs à 100 nanosecondes, et on l'écrit à côté du générateur

</div>

</div>

---
layout: section
---

# Débrief

- Quel bug a trouvé la machine, que ni la couverture ni les mutants n'avaient vu ?
- As-tu dû préciser une règle avec le métier ?
- Ta propriété pourrait-elle mentir, elle aussi ? Comment le savoir ?
- Quels tests d'exemples gardes-tu ?

---
codeSlide: true
---

# Trois outils, trois questions

<div class="mt-6 text-lg">

| | La question posée |
|---|---|
| **Couverture** | Quelles lignes ne sont jamais exécutées ? |
| **Mutation Testing** | Mes tests verraient-ils un changement dans le code qui existe ? |
| **Property-Based Testing** | Quelles entrées ai-je oubliées ? |

</div>

<div class="accent-badge mt-10">Aucun ne remplace les deux autres</div>

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-4 text-lg space-y-2">

- Une règle générale, pas une valeur : `forall(x, y, ...) la propriété tient`
- Les cas passants **et** les cas d'échec se prêtent aux propriétés
- Une propriété qui échoue se réduit (`shrinking`) au plus petit cas qui casse encore

</div>

<div class="accent-badge mt-6">Le bon test couvre ce que tu n'as pas pensé à tester</div>
