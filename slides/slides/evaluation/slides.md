---
routeAlias: evaluation
codeSlide: true
---

# Et dans ton projet ?

<div class="grid grid-cols-2 gap-4 mt-3">

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### 1. Auditer

Ta <a href="https://ythirion.github.io/outils-du-bouchonnois/pyramide/" target="_blank">pyramide actuelle ↗</a>, avec les **temps mesurés**.
Que valent vraiment ces tests ?

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]">

### 2. Proposer

Quelle stratégie serait plus adaptée ?
Et que choisis-tu de **ne pas tester** ?

</div>

<div class="bg-white p-4 border-t-5 border-[#2f5c4f]">

### 3. Agir

Corriger et ajouter des tests, avec **au moins deux concepts** du cours.

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### 4. Présenter

**5 minutes**, puis quelques questions sur ton code.

</div>

</div>

<div class="flex items-center gap-6 mt-5">

<div class="accent-badge">L'IA est autorisée, tu sais expliquer chaque test</div>

<a href="https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/blob/main/evaluation/enonce.md" target="_blank" class="text-sm">L'énoncé et le barème ↗</a>

</div>

<!--
Travail individuel, sur un de leurs projets. Un projet de groupe convient, si chacun rend son propre audit et ses propres tests.
Projet d'entreprise : seulement avec l'accord de l'entreprise.
La pyramide se dessine avec l'outil en ligne, qui s'ouvre sur celle du Bouchonnois.
Laisser 5 minutes pour que chacun choisisse son projet et le dise à son voisin.
À annoncer ici : la date de rendu et l'ordre de passage.
-->

---
codeSlide: true
---

# Dessine tes deux pyramides

<div class="flex items-center gap-8 mt-2">

<div class="flex-1 min-w-0">

1. Décris ton **architecture**
2. Remplis tes **étages** : nombre de tests, temps mesuré
3. Dis ce que chaque étage **traverse** : vrai, fake, ou rien
4. Passe côté **Cible**, et dessine ce que tu vises

<div class="accent-badge mt-5">Le coloriage proposé se vérifie</div>

</div>

<div class="w-1/2 flex-shrink-0">

<a href="https://ythirion.github.io/outils-du-bouchonnois/pyramide/" target="_blank"><img src="/evaluation/outil-pyramide.webp" alt="La pyramide du Bouchonnois dessinée avec l'outil (ouvrir l'outil)" class="rounded-lg" /></a>

<a href="https://ythirion.github.io/outils-du-bouchonnois/pyramide/" target="_blank" class="link-preview link-preview-sm mt-4">
  <div class="link-preview-title">La pyramide de tests</div>
  <div class="link-preview-url">ythirion.github.io/outils-du-bouchonnois/pyramide</div>
</a>

</div>

</div>

<!--
Ouvrir l'outil en direct : il démarre sur la pyramide du Bouchonnois, « Saisir mes chiffres » commence la leur.
Mesurer les temps : un étage à la fois, trois essais, garder celui du milieu.
Les chiffres restent dans le navigateur. Le lien de partage les contient : projet d'entreprise, seulement à l'enseignant.
-->

---
codeSlide: true
---

# Ce que tu rends

<div class="grid grid-cols-3 gap-4 mt-4">

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### STRATEGIE.md

- Tes deux pyramides : image, tableau, lien
- Tes constats, chacun avec un **fait**
- Tes risques, et ce que tu ne testes pas
- Où l'**IA** t'a aidé, et ce que tu as refusé

</div>

<div class="bg-white p-4 border-t-5 border-[#2f5c4f]">

### Tes tests

- Dans des **commits séparés**, ou une pull request
- Chacun a été vu en **échec**
- L'effet : avant et après, en **chiffres**

</div>

<div class="bg-white p-4 border-t-5 border-[#1b3b32]">

### 5 minutes

- **1 min** : le projet, et ce qui ferait mal
- **2 min** : la pyramide actuelle, et ta surprise
- **2 min** : la cible, et un test dont tu es fier

</div>

</div>

<div class="accent-badge mt-6">Le lien vers ton dépôt, et rien d'autre à envoyer</div>

<!--
Le modèle de STRATEGIE.md est dans l'énoncé : 2 à 3 pages, sans compter les pyramides.
À 5 minutes, on s'arrête.
Si une commande donnée ne lance pas les tests : -2.
-->

---
codeSlide: true
---

# Comment c'est noté

<div class="mt-3">

| | Points | Ce qui compte le plus |
|---|---|---|
| **Audit** | 6 | Des temps mesurés, des constats appuyés sur un fait |
| **Stratégie** | 5 | Partir des risques, assumer ce qu'on ne teste pas |
| **Tests** | 6 | Le bon concept au bon endroit, des tests vus en échec |
| **Présentation** | 3 | L'essentiel en 5 minutes, des choix défendus |

</div>

<div class="accent-badge mt-8">On note ton diagnostic, pas l'état du projet au départ</div>

<!--
Un projet presque sans tests n'est pas un handicap.
Deux concepts bien choisis valent mieux que six posés pour cocher des cases.
-->
