---
routeAlias: introduction
layout: section
---

<div class="flex items-center gap-16">

<div class="flex-1">

# Qui suis-je ?

<div class="accent-badge mb-6">Yoan Thirion</div>

- Responsable de la pédagogie - [école Coda Dijon](https://coda.school/)
- Software Crafter, Coach Agile, Juste un Dév
- GitHub : [@ythirion](https://github.com/ythirion)
- LinkedIn : [yoanthirion](https://www.linkedin.com/in/yoanthirion/)

</div>

<img src="/ythirion.webp" class="w-56 h-56 rounded-full object-cover flex-shrink-0" style="border: 4px solid var(--sv-yellow)" />

</div>

---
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

Puis : contrats, tests de bout en bout, tests générés par IA, spécification formelle et CI

<div class="accent-badge mt-6">Un rendu individuel après le module</div>

---
layout: section
---

# Comment on travaille

- On part toujours d'un **symptôme** dans le code, jamais d'un outil
- On cherche **avant** d'avoir l'explication
- On travaille à deux ou trois, un seul clavier, on tourne
- Chaque histoire a son énoncé dans `histoires/`, et son corrigé dans une branche `solutions/`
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
