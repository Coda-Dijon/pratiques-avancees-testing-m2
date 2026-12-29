---
routeAlias: introduction
layout: section
---

# Qui connait le Bouchonnois ?

<img src="/inconnus.webp" class="w-3/5 mx-auto rounded-lg" />

---
layout: image
image: /quote-chasseurs.webp
---

---
codeSlide: true
---

<div class="flex items-center gap-12">

<div class="flex-1">

# Le contexte

> Nos valeureux chasseurs du Bouchonnois ont besoin de pouvoir gérer leurs parties de chasse.

<div class="accent-badge mt-6">Ils font appel à nous, devs du Bouchonnois, pour les aider à faire évoluer ce système</div>

</div>

<img src="/chasseur.webp" class="w-1/2 max-h-[440px] object-contain flex-shrink-0" />

</div>

---
codeSlide: true
---

# Sur le papier, tout va bien

<div class="grid grid-cols-2 gap-10 mt-8 text-lg">

<div>

### Ce que disent les outils

- Tous les tests sont verts
- 100 % de couverture
- Aucun warning à la compilation

</div>

<div v-click>

### Ce que dit l'équipe

- Plus personne n'ose toucher au code
- Chaque évolution prend plus de temps que la précédente
- On livre en croisant les doigts

</div>

</div>

<div class="accent-badge mt-10" v-click>À qui faire confiance ?</div>

---
layout: section
---

# Un seul fil rouge : le Bouchonnois

1. <Link to="histoire-1">Le bon test ne ment pas</Link> : Mutation Testing
2. <Link to="histoire-2">Le bon test, on le lit</Link> : Test Data Builders
3. <Link to="histoire-3">Le bon test, parfois, ne s'écrit pas à la main</Link> : Approval Testing
4. <Link to="histoire-4">Le bon test couvre ce que tu n'as pas pensé à tester</Link> : Property-Based Testing
5. <Link to="histoire-5">Le bon test protège l'architecture</Link> : fitness functions
6. <Link to="histoire-6">Le bon test va jusqu'au bout</Link> : tests de bout en bout
7. <Link to="histoire-7">Le bon test tient parole</Link> : contrats entre services
8. <Link to="histoire-8">Le bon test n'oublie personne</Link> : accessibilité
9. <Link to="histoire-9">Le test généré par IA ne se croit pas sur parole</Link> : juger et améliorer

Puis : <Link to="force">Que la force soit avec vous</Link> : CI et stratégie de test

<div class="accent-badge mt-6">À la fin : la même chose, sur <Link to="evaluation">un de tes projets</Link></div>

---
layout: section
---

# Comment on travaille

- On part toujours d'un **symptôme** dans le code, jamais d'un outil
- On cherche **avant** d'avoir l'explication
- On travaille à deux ou trois, un seul clavier, on tourne
- Chaque histoire a son énoncé dans `histoires/`, et son corrigé dans la branche `solution`
- Un test qu'on n'a jamais vu échouer ne compte pas

---
layout: atelier
---

# Ton pire test

À deux, racontez-vous :

- un test qui t'a fait perdre du temps
- un test qui t'a sauvé la mise

Puis complétez la phrase, sur un post-it : **« Un bon test, c'est un test qui... »**

<!--
Durée indicative : 10 min

Garder les post-it au mur pendant tout le module : le ticket de sortie et la conclusion y reviennent.
-->
