---
routeAlias: histoire-8
layout: image
image: /08.le-bon-test-noublie-personne/cover.webp
---

---
layout: atelier
enonce: histoires/08, mets-toi à sa place
lien: 08.le-bon-test-noublie-personne/enonce.md#mets-toi-à-sa-place
---

# Mets-toi à sa place

Tu vois très mal. La souris ne te sert à rien : tu avances au **clavier**.

1. Range ta souris, et baisse la luminosité de ton écran au minimum
2. Démarre une partie de chasse, avec `Tab`, `Entrée` et `Espace`
3. Reviens à la liste, et rouvre ta partie

<div class="accent-badge mt-6">À quel moment as-tu eu envie d'abandonner ?</div>

<!--
Durée indicative : 10 min, système déjà démarré.
Sur Mac, Safari saute les liens avec Tab par défaut : prendre Chrome.
Demander ce qu'ils ont **ressenti**, avant de parler de code.
C'est une mise en situation, pas une simulation fidèle : une personne concernée a ses habitudes et ses outils.
-->

---
codeSlide: true
---

# Vingt-huit Tab, puis l'abandon

<div class="grid grid-cols-[1fr_15rem] gap-6 mt-2">

<Film nom="08.le-bon-test-noublie-personne/parcours-clavier" titre="Une personne qui voit flou démarre une partie au clavier, et n'arrive pas à la rouvrir" />

<div class="text-sm space-y-3">

<div v-click><b>« 3 quoi ? »</b><br/>Un champ sans nom. On devine, et on se trompe.</div>
<div v-click><b>« Mon chasseur a disparu ! »</b><br/>Un bouton qui ne dit pas ce qu'il fait.</div>
<div v-click><b>« C'est cassé ? C'est moi ? »</b><br/>Un refus affiché, mais jamais annoncé.</div>
<div v-click><b>« J'abandonne. »</b><br/>Une partie qui ne s'ouvre qu'à la souris.</div>

</div>

</div>

<div class="accent-badge mt-4" v-click>Ce n'est pas elle qui a un problème, c'est notre site</div>

<!--
Durée du film : un peu plus d'une minute, sans son. Laisser regarder sans commenter, puis cliquer.
Le film montre le vrai front de `main`. « Ce que j'entends » vient de ce que le navigateur annonce aux lecteurs d'écran ; les pensées sont écrites par nous.
Pour le refaire : `slides/scripts/filmer-parcours-clavier.mjs`.
-->

---
codeSlide: true
---

# Comment l'éviter ?

<div class="grid grid-cols-4 gap-4 mt-6 text-sm">

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### On dessine

Chaque champ a un nom **visible**, chaque texte se détache du fond.

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]" v-click>

### On code

Du HTML **natif** d'abord : un lien pour aller, un bouton pour agir, une étiquette par champ.

</div>

<div class="bg-white p-4 border-t-5 border-[#2f5c4f]" v-click>

### On relit

On lâche la souris **deux minutes**, avant de valider.

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]" v-click>

### On livre

Avec de **vraies personnes** concernées, régulièrement.

</div>

</div>

<div class="mt-8 text-lg" v-click>

Et dans six mois, quand l'équipe aura changé ?

</div>

<div class="accent-badge mt-4" v-click>Une bonne intention ne protège rien dans la durée</div>

<!--
Faire chercher d'abord : à quel moment du projet chacune des quatre frustrations aurait-elle pu être évitée ?
-->

---
codeSlide: true
---

# Les caractéristiques portent le système

<Caracteristiques />

<div class="accent-badge mt-4" v-click="2">Personne ne l'a demandée. Tout le monde en dépend.</div>

<div class="text-xs mt-3 opacity-80">D'après Mark Richards et Neal Ford, <em>Fundamentals of Software Architecture</em> (O'Reilly, 2020)</div>

<!--
Une caractéristique d'architecture : un critère de succès non fonctionnel, qui influence la structure, et qui est critique pour l'application.
Clic : où sont la sobriété, l'accessibilité, la durabilité ? Pas dans la liste habituelle.
Demander : en quoi l'accessibilité influence-t-elle la structure du front ? (composants natifs, ordre de la page, gestion des messages)
-->

---
codeSlide: true
---

# Une fitness function de plus

<div class="mt-2">

Un test qui mesure si le système **respecte encore** une caractéristique, comme à l'histoire 5.

</div>

<div class="mt-4">

| Caractéristique | Ce qu'elle exige | Sa fitness function |
|---|---|---|
| Structure | Le métier ne dépend pas de l'infrastructure | `ArchUnitNET` |
| **Accessibilité** | HTML natif, clavier, contrastes | **zéro violation `axe`**, et un parcours au clavier |

</div>

<div class="mt-5" v-click>

Un bouton sans nom fait échouer le test, **comme** une dépendance interdite.

</div>

<div class="accent-badge mt-5" v-click>Sans fitness function, une caractéristique reste un vœu pieux</div>

<div class="text-xs mt-3 opacity-80">Ford, Parsons, Kua : <em>Building Evolutionary Architectures</em> (O'Reilly, 2017)</div>

---
codeSlide: true
---

# Deux façons de vérifier

<div class="grid grid-cols-2 gap-8 mt-4">

<Etape :numero="1" titre="axe lit la page">
  <rect x="10" y="14" width="150" height="126" fill="#faf7f0" stroke="#10241f" stroke-width="4" />
  <path d="M28 42h110M28 66h80M28 114h60" stroke="#9aa8a3" stroke-width="8" />
  <rect x="26" y="82" width="70" height="16" fill="#f2c14e" />
  <circle cx="190" cy="78" r="34" fill="none" stroke="#dd7a4c" stroke-width="7" />
  <path d="M214 102l30 30" stroke="#dd7a4c" stroke-width="9" stroke-linecap="round" />
  <template #legende>Il applique des règles à ce qui est affiché : un nom, un contraste. Une ligne par écran.</template>
</Etape>

<Etape v-click :numero="2" titre="Un parcours s'en sert">
  <g fill="#fff" stroke="#10241f" stroke-width="4">
    <rect x="8" y="50" width="66" height="54" /><rect x="100" y="50" width="66" height="54" /><rect x="192" y="50" width="70" height="54" />
  </g>
  <g style="font: 700 17px Quicksand, sans-serif; text-anchor: middle" fill="#1b3b32">
    <text x="41" y="83">Tab</text><text x="133" y="83">Tab</text><text x="227" y="83">Entrée</text>
  </g>
  <path d="M78 77h18M170 77h18" stroke="#dd7a4c" stroke-width="5" />
  <template #legende>Il fait ce que ferait une personne sans souris, ou sans écran, et vérifie qu'il arrive au bout.</template>
</Etape>

</div>

<div class="accent-badge mt-6">En France, le référentiel s'appelle le RGAA</div>

---
codeSlide: true
---

# axe, en code

```ts {all|1-3|5-8|10|all}
const { violations } = await new AxeBuilder({ page })
  .withTags(['RGAAv4', 'wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa'])
  .analyze()

const rapport = violations.flatMap(({ id, help, tags, nodes }) => {
  const criteres = tags.filter((tag) => tag.startsWith('RGAA-')).join(', ')
  return nodes.map(({ target }) => `${criteres} · ${id} · ${target.join(' ')} : ${help}`)
})

expect(rapport, rapport.join('\n')).toEqual([])
```

<div class="mt-6 text-lg">

Le message d'échec dit **quel élément**, **quelle règle** et **quel critère**.

</div>

<div class="accent-badge mt-6">axe ne juge que ce qui est à l'écran</div>

---
layout: atelier
enonce: histoires/08, partie 1
lien: 08.le-bon-test-noublie-personne/enonce.md#ta-mission-partie-1--demande-à-axe
---

# Demande à axe

1. Écris `verifierAccessible(page)`
2. Vérifie trois écrans : le formulaire, une partie en cours, la liste
3. Corrige le front, un défaut à la fois

<div class="accent-badge mt-6">Un test vert ? Qu'y avait-il à l'écran ?</div>

<!--
Durée indicative : 35 min
Relance : si aucune partie n'est en cours, le badge orange n'est pas affiché, et la liste passe au vert.
-->

---
layout: correction
enonce: histoires/08, partie 1
---

# Trois défauts, trois adresses

```text
RGAA-11.1.1 · label · input[value="3"] : Form elements must have labels
RGAA-11.9.1 · button-name · .bouton-icone : Buttons must have discernible text
RGAA-3.2.1 · color-contrast · .badge : Elements must meet minimum color contrast ratio thresholds
```

```tsx
<label htmlFor="galinettes">Galinettes</label>
<input id="galinettes" type="number" … />

<button type="button" aria-label={`Retirer ${chasseur.nom || 'ce chasseur'}`} … >
```

<div class="accent-badge mt-6">Tout est vert. As-tu repris ton parcours sans souris ?</div>

---
codeSlide: true
---

# Un test qui casse pour rien

Un sélecteur CSS lie le test à l'**implémentation**, pas au **comportement**.

```ts
await page.locator('.champ-court input').first().fill('3')
await page.locator('.bouton-principal').click()
await page.locator('.carte > div:nth-child(2) h3').click()
```

<div class="mt-4 text-lg">

Une classe renommée, et tout est rouge. Pourtant, **l'application fonctionne toujours**.

</div>

<div class="grid grid-cols-3 gap-4 mt-5 text-sm" v-click>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### Robuste

Un sélecteur **ARIA** ne dépend pas du CSS

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]">

### Accessible

Il oblige à écrire du HTML qui a du **sens**

</div>

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### Expressif

Il dit ce que fait l'**utilisateur**

</div>

</div>

<!--
Reprendre un sélecteur CSS de leurs Page Objects : que se passe-t-il si on change la charte ?
-->

---
codeSlide: true
---

# Quel sélecteur choisir ?

<div class="text-sm mt-2">

| | Sélecteur | Avec Playwright | Quand ? |
|---|---|---|---|
| **1** | Rôle et nom | `getByRole('button', { name: 'Tirer' })` | Toujours en premier |
| **2** | Étiquette | `getByLabel('Galinettes')` | Un champ de formulaire |
| **3** | Texte visible | `getByText('Aucune partie')` | Un contenu qui n'est ni un bouton, ni un lien |
| **4** | Placeholder | `getByPlaceholder('Votre email')` | Un champ sans étiquette... à corriger |
| **5** | Texte alternatif | `getByAltText('Logo')` | Une image |
| **6** | Identifiant de test | `getByTestId('journal')` | En dernier recours |
| ❌ | CSS, XPath | `locator('.bouton-principal')` | À éviter |

</div>

<div class="flex items-center gap-6 mt-4">

<div class="accent-badge" v-click>Descendre d'une ligne, c'est se demander pourquoi</div>

<a href="https://playwright.dev/docs/locators" target="_blank" class="text-sm">La documentation de Playwright ↗</a>

</div>

<!--
Testing Library propose les mêmes sélecteurs, dans un ordre très proche : ce réflexe sert aussi pour les tests de composants.
Le rôle vient du HTML : `<button>` a le rôle `button`, `<a href>` le rôle `link`, `<h1>` le rôle `heading`. Rien à ajouter.
-->

---
codeSlide: true
---

# HTML testable, HTML accessible

<div class="grid grid-cols-2 gap-6 mt-2">

<div>

```html
<!-- getByLabel ne trouve rien -->
<span>Galinettes</span>
<input type="number" />

<!-- getByLabel('Galinettes') -->
<label for="galinettes">Galinettes</label>
<input id="galinettes" type="number" />
```

</div>

<div v-click>

```html
<!-- getByRole ne trouve pas de nom -->
<button><svg>…</svg></button>

<!-- getByRole('button', { name: … }) -->
<button aria-label="Retirer Dédé">
  <svg>…</svg>
</button>
```

</div>

</div>

<div class="mt-6 text-lg" v-click>

`getByRole` et `getByLabel` lisent la page **comme un lecteur d'écran** : par le rôle et le nom de chaque élément. S'ils ne trouvent pas ton bouton, lui non plus.

</div>

<div class="accent-badge mt-5" v-click>Tu testes ton front, et son accessibilité avec</div>

<!--
Chaque test front écrit ainsi vérifie déjà un peu l'accessibilité, sans test de plus.
Ça ne remplace pas axe : ces sélecteurs ne voient ni les contrastes, ni l'ordre de lecture.
-->

---
layout: atelier
enonce: histoires/08, partie 2
lien: 08.le-bon-test-noublie-personne/enonce.md#ta-mission-partie-2--ce-quaxe-ne-voit-pas
---

# Ce qu'axe ne voit pas

1. Un test qui rouvre une partie **au clavier**, puis la correction
2. Démarre avec 0 galinette : comment une personne aveugle sait-elle que c'est refusé ?
3. Tes `Page Objects` passent-ils encore par des classes CSS ?

<div class="accent-badge mt-6">Ton test peinait à trouver ce champ. Qui d'autre ?</div>

<!--
Durée indicative : 30 min
-->

---
layout: correction
enonce: histoires/08, partie 2
---

# Une carte, ou un lien ?

```tsx
<div className="carte" onClick={() => navigate(`/parties/${partie.id}`)}>   // avant
<h3><Link to={`/parties/${partie.id}`}>{partie.terrain}</Link></h3>         // après
```

```ts
await parties.lien(terrain).press('Enter')
await expect(partie.titre).toHaveText(terrain)
```

```tsx
<p className="refus" role="alert">{message}</p>
```

```ts
await formulaire.demarrer({ ...unePartie(), galinettes: 0 })
await expect(formulaire.refus).toContainText('galinette')    // getByRole('alert')
```

---
codeSlide: true
---

# Cinq défauts, axe en voit trois

<CeQuOnEntend />

<div class="accent-badge mt-5">axe vert ne veut pas dire « accessible »</div>

<!--
Les phrases du lecteur d'écran sont approchées : chaque logiciel a sa formule.
Les contrastes sont calculés sur les couleurs du front ; le RGAA demande au moins 4,5 pour ce texte.
-->

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-6 text-lg space-y-3">

- L'accessibilité est une **caractéristique d'architecture** : ces tests sont sa fitness function
- **axe** coûte une ligne par écran : lance-le partout
- Un **parcours** au clavier trouve ce qu'aucune règle ne sait lire
- `getByRole` et `getByLabel` cherchent comme un lecteur d'écran : si ton test ne trouve pas, lui non plus
- Le reste se vérifie **à la main**, avec de vraies personnes

</div>

<div class="accent-badge mt-10">Le bon test n'oublie personne</div>
