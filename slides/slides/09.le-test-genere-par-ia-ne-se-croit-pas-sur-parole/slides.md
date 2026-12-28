---
routeAlias: histoire-9
layout: image
image: /09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/cover.webp
---

---
layout: atelier
enonce: histoires/09, partie 1
lien: 09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/enonce.md#ta-mission-partie-1--génère
---

# Génère

1. Prépare le dossier isolé, avec `preparer.sh`
2. Donne ce prompt à ton IA, sans rien ajouter :

> Écris les tests unitaires de `Tirer` et `TirerSurUneGalinette`, dans `PartieDeChasseService`.

3. Lis le résultat **deux minutes**, sans rien retoucher

<div class="accent-badge mt-6">Ta note sur 10, à chaud ?</div>

<!--
Durée indicative : 15 min
Noter les notes au tableau : on les compare après la partie 2.
Pas d'IA ou pas de réseau : `preparer.sh ../bouchonnois-ia prompt-simple`.
-->

---
codeSlide: true
---

# Tu sais déjà la juger

<div class="grid grid-cols-3 gap-4 mt-2 text-sm">

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### Ment-elle ?

Les mutants survivants, pas la couverture

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### Se lit-elle ?

Un test au hasard, 5 secondes

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### Se répète-t-elle&nbsp;?

Un constructeur change : combien de tests à reprendre ?

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]">

### Qu'a-t-elle oublié ?

Les règles de l'Example Mapping, les valeurs étranges

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]">

### Valide-t-elle un bug ?

Un test **vert**, sur un comportement que tu refuserais

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### Suit-elle nos choix ?

Nommage, builders, fake ou mocks

</div>

</div>

<div class="accent-badge mt-5">Une preuve par réponse, pas une impression</div>

---
layout: atelier
enonce: histoires/09, partie 2
lien: 09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/enonce.md#ta-mission-partie-2--juge
---

# Juge la suite des autres

1. Échange ta suite avec un autre binôme
2. Réponds aux six questions, preuves à l'appui
3. Donne une **nouvelle note**

<div class="accent-badge mt-6">Même prompt pour tous : mêmes suites ?</div>

<!--
Durée indicative : 40 min, puis 15 min de mise en commun.
Stryker affiche un score pour tout le service : faire lire les mutants des deux méthodes dans le rapport.
Relance : « lis chaque test vert à voix haute, comme une règle du métier. Laquelle te fait tiquer ? »
-->

---
layout: correction
enonce: histoires/09, partie 2
---

# Une très bonne suite...

<div class="grid grid-cols-4 gap-4 mt-6 text-center">

<div class="bg-white p-5"><div class="text-4xl font-bold">18</div>tests verts</div>
<div class="bg-white p-5"><div class="text-4xl font-bold">100 %</div>de couverture</div>
<div class="bg-white p-5"><div class="text-4xl font-bold">58 / 60</div>mutants tués</div>
<div class="bg-white p-5"><div class="text-4xl font-bold">1 min</div>pour l'obtenir</div>

</div>

<div class="mt-8 text-lg">

Les noms se lisent, le fake est propre, les événements sont vérifiés. Et les deux mutants restants ne changent rien au comportement.

</div>

<div class="accent-badge mt-6" v-click>Notre suite de départ en tuait 42</div>

<!--
Le dire honnêtement : la suite est bonne. Mesures sur les deux méthodes demandées, avec Claude Sonnet 5.6, en décembre 2026.
Une seconde génération, même prompt : 18 tests aussi, même score, mais d'autres noms, sans accents, et un fake qui copie les parties.
Une autre IA donnera autre chose : partir de ce que les étudiants ont trouvé.
-->

---
layout: correction
enonce: histoires/09, partie 2
---

# ... qui valide un bug

```csharp {all|4-5|8|9-10|all}
// Comportement actuel : les galinettes sont vérifiées avant le statut de la partie
[Theory]
[InlineData(PartieStatus.EnCours)]
[InlineData(PartieStatus.Apéro)]
[InlineData(PartieStatus.Terminée)]
public void Échoue_quand_il_n_y_a_plus_de_galinettes(PartieStatus status)
{
    var partie = UnePartie(status, galinettes: 0);
    Check.ThatCode(() => Service.TirerSurUneGalinette(partie.Id, Bernard))
        .Throws<TasTropPicoléMonVieuxTasRienTouché>();
    …
```

<div class="mt-5 text-lg" v-click>

Un tir **pendant l'apéro**, refusé pour une autre raison, et sans trace dans le journal. Le test est vert : qui corrigera ce bug verra un test rouge.

</div>

<div class="accent-badge mt-4" v-click>C'est sacré, pourtant</div>

<!--
Les deux générations avec ce prompt ont écrit ce test, et l'ont signalé dans leur réponse. Qui lit la réponse jusqu'au bout ?
Le golden master de l'histoire 3 avait photographié la même chose : on savait que c'était une photo.
Autre oubli : aucune des deux n'essaie un nombre de balles négatif.
-->

---
codeSlide: true
---

# Le miroir, ou le juge ?

<div class="grid grid-cols-2 gap-8 mt-4">

<Etape :numero="1" titre="Le code dicte le test">
  <rect x="10" y="50" width="88" height="60" fill="#dd7a4c" stroke="#10241f" stroke-width="4" />
  <rect x="172" y="50" width="88" height="60" fill="#dd7a4c" stroke="#10241f" stroke-width="4" />
  <path d="M106 80h52M148 70l12 10-12 10" fill="none" stroke="#10241f" stroke-width="5" />
  <path d="M135 14v28M135 118v28" stroke="#9aa8a3" stroke-width="5" stroke-dasharray="7 6" />
  <g style="font: 700 18px Quicksand, sans-serif; text-anchor: middle" fill="#10241f">
    <text x="54" y="86">Code</text><text x="216" y="86">Test</text>
  </g>
  <template #legende>Le test décrit ce que le code fait. Le bug est recopié avec le reste, et tout est vert.</template>
</Etape>

<Etape v-click :numero="2" titre="Le métier dicte le test">
  <rect x="91" y="4" width="88" height="46" fill="#f2c14e" stroke="#10241f" stroke-width="4" />
  <rect x="10" y="104" width="88" height="50" fill="#dd7a4c" stroke="#10241f" stroke-width="4" />
  <rect x="172" y="104" width="88" height="50" fill="#2f5c4f" stroke="#10241f" stroke-width="4" />
  <path d="M182 34l34 58M206 84l11 10 5-14" fill="none" stroke="#10241f" stroke-width="5" />
  <path d="M164 129h-52M122 119l-12 10 12 10" fill="none" stroke="#10241f" stroke-width="5" />
  <g style="font: 700 18px Quicksand, sans-serif; text-anchor: middle" fill="#10241f">
    <text x="135" y="33">Métier</text><text x="54" y="135">Code</text><text x="216" y="135" fill="#fff">Test</text>
  </g>
  <template #legende>Le test décrit ce que le code devrait faire. Quand ils se contredisent, le test est rouge.</template>
</Etape>

</div>

<div class="accent-badge mt-6">Sans les règles du métier, l'IA ne peut écrire que le premier</div>

---
codeSlide: true
---

# Flou, ou ancré ?

<div class="grid grid-cols-2 gap-6 mt-5">

<div class="bg-white p-5 border-t-5 border-[#b3261e]">

### Flou

« Des tests **lisibles** »

« Suis les **bonnes pratiques** »

« Teste **plein de valeurs** »

</div>

<div class="bg-white p-5 border-t-5 border-[#14704a]" v-click>

### Ancré

« **Test Data Builder** (Nat Pryce) »

« Un **Fake**, pas de mock »

« **Property-Based Testing**, avec FsCheck »

</div>

</div>

<div class="mt-6 text-lg" v-click>

Un **semantic anchor** : le nom d'une pratique précise et bien documentée. Le modèle l'a lue cent fois, tu n'as pas à la réexpliquer.

</div>

<div class="accent-badge mt-4" v-click>Un doute ? « À quels concepts associes-tu ce terme ? »</div>

<div class="text-xs mt-3 opacity-80">Catalogue : <a href="https://llm-coding.github.io/Semantic-Anchors/" target="_blank">llm-coding.github.io/Semantic-Anchors</a></div>

<!--
Ces mots, ils les connaissent tous : c'est le vocabulaire du module. Ils marchent aussi entre humains.
Une ancre dit **comment** écrire le test. Elle ne dit rien du métier.
-->

---
codeSlide: true
---

# Un prompt en quatre blocs

<div class="grid grid-cols-4 gap-4 mt-6 text-sm">

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### Ce qui est vrai

Les **règles du métier**, et qui a raison si le code les contredit

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]" v-click>

### Comment

Des **ancres**, et un de tes tests en **exemple**

</div>

<div class="bg-white p-4 border-t-5 border-[#2f5c4f]" v-click>

### Quand s'arrêter

Une **commande** à lancer, pas « de qualité »

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]" v-click>

### Ce qui reste flou

Ses **doutes**, et les questions à poser au métier

</div>

</div>

<div class="mt-8 text-lg" v-click>

Et avant le premier test : fais-lui **lister les cas**. Relire dix lignes va plus vite que relire dix tests.

</div>

---
layout: atelier
enonce: histoires/09, partie 3
lien: 09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/enonce.md#ta-mission-partie-3--améliore-le-prompt
---

# Améliore le prompt

1. Prépare un **nouveau** dossier
2. Écris un meilleur prompt : règles, ancres, fin vérifiable, doutes
3. Relance, et reprends la grille

<div class="accent-badge mt-6">Qu'est-ce qui n'a pas changé ?</div>

<!--
Durée indicative : 25 min. La génération prend quelques minutes de plus que la première : faire relire le prompt d'un voisin pendant ce temps.
Les règles sont dans l'Example Mapping. Il ne dit pas quel refus l'emporte : c'est une question pour le métier (toi).
-->

---
layout: correction
enonce: histoires/09, partie 3
---

# Le second prompt

```md {all|1-4|6-10|12-14|all}
# Ce que le métier attend
- Pendant l'apéro ou une fois la partie terminée, tout tir est refusé
  pour cette raison, et la tentative est notée dans les événements. (…)
Ces règles font foi, pas le code. Si le code en contredit une, garde le test rouge.

# Comment
- Cas : Example Mapping. Pour chaque règle, des exemples acceptés et des exemples refusés.
- Données : Test Data Builder (Nat Pryce).
- Repository : un Fake, pas de mock.
- Invariants : Property-Based Testing, avec FsCheck. (…)

# Tu as fini quand
- `dotnet stryker` ne laisse aucun mutant survivant dans ces deux méthodes. (…)
- Tu m'as listé les tests rouges, et les questions à poser au métier.
```

<!--
En entier : `histoires/09…/suites/prompt-enrichi/prompt.md`.
-->

---
layout: correction
enonce: histoires/09, partie 3
---

# Le même cas, l'attente inverse

```csharp {all|5|7-9|all}
[Fact]
public async Task
    Pendant_l_apéro_un_tir_sur_un_terrain_sans_galinette_est_refusé_à_cause_de_l_apéro_et_noté()
{
    var avant = await Étant(UnePartieDeChasse().PendantLApéro().SansGalinette());
    var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");
    await Assert.ThrowsAsync<OnTirePasPendantLapéroCestSacré>(tir);
    Check.That(await Enregistrée(avant.Id))
        .ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!");
}
```

<div class="mt-5 text-lg" v-click>

**3 rouges sur 26**, un seul bug. Et une question : que faire d'un chasseur inscrit avec `-1` balle ?

</div>

<div class="accent-badge mt-4" v-click>Rouge, et c'est une bonne nouvelle</div>

<!--
Le builder, le Fake, l'assertion métier : tout vient des histoires précédentes.
Autres questions posées : deux chasseurs peuvent-ils porter le même nom ? Un chasseur inconnu laisse-t-il une trace ?
Les balles négatives sont signalées dans la réponse, mais aucun test ne les couvre : lire la réponse compte autant que lire les tests.
-->

---
codeSlide: true
---

# Qu'est-ce qui a compté ?

<QuatrePrompts />

<div class="mt-5 text-lg" v-click>

Les **ancres** disent comment écrire un test. Seules les **règles** disent ce qu'il doit attendre.

</div>

<div class="accent-badge mt-4" v-click>Même score de mutation, que le bug soit trouvé ou validé</div>

<!--
Même modèle, dossiers séparés. Les lignes 2 et 3 reprennent un seul bloc du second prompt ; la dernière est le prompt entier, avec `dotnet stryker` comme fin. Une seule génération pour les deux lignes du milieu, deux pour les autres : c'est une observation, pas une étude.
Le prompt entier prend quatre à sept minutes, le simple une.
« Pas testé » : l'IA a signalé le cas dans sa réponse, et demandé la règle.
Le bug : tirer sur un terrain vide pendant l'apéro ou après la fin.
-->

---
codeSlide: true
---

# Déléguer, ou décider ?

<div class="grid grid-cols-2 gap-6 mt-5">

<div class="bg-white p-5 border-t-5 border-[#2f5c4f]">

### L'IA fait bien

- Écrire les builders, le fake, les assertions
- Dérouler les cas une fois la règle connue
- Chasser les mutants survivants
- Poser les questions qu'on a oubliées

</div>

<div class="bg-white p-5 border-t-5 border-[#dd7a4c]" v-click>

### Toi seul peux dire

- Quelle est la **règle**
- Si un test vert décrit un **bug**
- Quels tests **garder** : tu les maintiendras
- Quel code tu as le **droit** de lui donner

</div>

</div>

<div class="accent-badge mt-6" v-click>Lis d'abord ce que le test attend, ensuite comment il le vérifie</div>

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-6 text-lg space-y-3">

- Une suite générée se juge comme les autres, avec les **mêmes outils**
- Sans règle du métier, elle décrit le code, **bugs compris**
- Le Mutation Testing dit si un test **surveille** le code, pas s'il a **raison**
- Des mots précis, une fin vérifiable, des doutes à lister : un bon prompt ressemble à une **bonne spécification**

</div>

<div class="accent-badge mt-10">Le test généré par IA ne se croit pas sur parole</div>
