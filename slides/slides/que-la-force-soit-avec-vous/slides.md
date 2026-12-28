---
routeAlias: force
layout: image
image: /que-la-force-soit-avec-vous/cover.webp
---

<!--
Deux sujets pour continuer sans nous : garder des tests utiles à chaque push (la CI), et choisir quoi tester selon le contexte.
Pas d'atelier ici : on explique l'idée, et ce qu'on pourrait en faire sur le Bouchonnois.
-->

---
codeSlide: true
---

# Un retour tardif ne sert plus

<div class="grid grid-cols-3 gap-6 mt-6 text-center">

<div class="bg-white p-6 border-t-5 border-[#14704a]">
<div class="text-4xl font-bold mb-3">10 s</div>
« Ah oui. »<br/>Je corrige, j'ai encore tout en tête
</div>

<div class="bg-white p-6 border-t-5 border-[#f2c14e]" v-click>
<div class="text-4xl font-bold mb-3">10 min</div>
« C'était quoi, déjà ? »<br/>Je suis passé à autre chose
</div>

<div class="bg-white p-6 border-t-5 border-[#b3261e]" v-click>
<div class="text-4xl font-bold mb-3">1 h</div>
« Relance, ça passera. »<br/>Plus personne ne lit le message
</div>

</div>

<div class="mt-8 text-lg" v-click>

Une CI ne sert pas à lancer **tous** les tests. Elle sert à dire **vite** si l'on peut continuer.

</div>

<div class="accent-badge mt-5" v-click>Au-delà de dix minutes, on contourne</div>

<!--
Demander : combien de temps dure la CI dans votre entreprise ? Que faites-vous pendant ce temps ?
Dix minutes : le repère proposé par Kent Beck dans Extreme Programming (« ten-minute build »).
-->

---
codeSlide: true
---

# Quoi, et à quel moment ?

<div class="mt-2 text-sm">

| Moment | On attend | Aujourd'hui | Ce qu'on pourrait ajouter |
|---|---|---|---|
| **Avant le push** | quelques secondes | Tests unitaires, tests du front | Règles d'architecture |
| **À chaque push** | 2 à 3 minutes | Tout le reste, avec Postgres | Contrats `Pact`, `axe` |
| **Avant de livrer** | 10 minutes | Rien | Quelques parcours E2E, `can-i-deploy` |
| **Chaque semaine** | peu importe | `Stryker` | Les E2E, 20 fois de suite |

</div>

<div class="mt-6 text-lg" v-click>

Plus un test est **lent** ou **instable**, plus il descend dans ce tableau.

</div>

<div class="accent-badge mt-5" v-click>Le même test, au mauvais moment, devient un obstacle</div>

<!--
Ouvrir `.github/workflows/ci.yml` et `mutation.yml` : c'est le pipeline réel du dépôt. « Tout le reste » : intégration, Sonar, EcoIndex, secrets.
Faire débattre : faut-il lancer les E2E à chaque push ? Et axe ?
-->

---
codeSlide: true
---

# Garder une CI rapide

<div class="grid grid-cols-2 gap-5 mt-4">

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### Échouer tôt

Les tests rapides d'abord. S'ils sont rouges, le reste ne démarre pas.

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]" v-click>

### En parallèle

Le back et le front n'ont pas à s'attendre.

</div>

<div class="bg-white p-4 border-t-5 border-[#2f5c4f]" v-click>

### Seulement ce qui change

`dotnet stryker --since:main` ne mute que les fichiers modifiés.

</div>

<div class="bg-white p-4 border-t-5 border-[#b3261e]" v-click>

### Pas d'instables

Un test qui échoue au hasard sort de la CI le jour même. On le répare, ou on le supprime.

</div>

</div>

<div class="accent-badge mt-6" v-click>Mesure la durée de ta CI comme une fitness function</div>

---
codeSlide: true
---

# De quoi as-tu peur ?

<div class="mt-1 text-sm">

| Ma peur | Ce qui peut m'aider |
|---|---|
| Mes tests ne voient rien | **Mutation Testing** |
| Personne n'ose toucher à ce code | **Approval Testing**, puis refactoring |
| Une valeur à laquelle je n'ai pas pensé | **Property-Based Testing** |
| Le métier finit par dépendre de la base | **Tests d'architecture** |
| L'autre équipe change son API | **Contrats** |
| Tout marche, sauf une fois assemblé | Quelques **tests de bout en bout** |
| Quelqu'un ne peut pas s'en servir | **axe**, et un parcours au clavier |

</div>

<div class="accent-badge mt-5" v-click>On part du risque, jamais de l'outil</div>

<style>
td, th { padding-block: 0.42rem !important; }
</style>

<!--
Faire citer une peur vécue en entreprise, puis chercher la ligne. Rien ne correspond ? C'est peut-être du monitoring, pas un test.
-->

---
codeSlide: true
---

# Trois contextes, trois choix

<div class="grid grid-cols-3 gap-5 mt-4 text-sm">

<div class="bg-white p-4 border-t-5 border-[#f2c14e]">

### Un prototype

On cherche encore la bonne idée.

**D'abord** : quelques tests sur la règle qui compte

**Pas encore** : E2E, contrats, mutants

</div>

<div class="bg-white p-4 border-t-5 border-[#dd7a4c]" v-click>

### Un vieux système

Il rapporte de l'argent, et fait peur.

**D'abord** : un golden master, là où l'on doit modifier

**Pas encore** : viser 80 % de couverture partout

</div>

<div class="bg-white p-4 border-t-5 border-[#2f5c4f]" v-click>

### Dix équipes

Chacune livre quand elle veut.

**D'abord** : des contrats, des règles d'architecture

**Pas encore** : un environnement commun pour tout tester

</div>

</div>

<div class="accent-badge mt-6" v-click>Une bonne stratégie dit aussi ce qu'elle ne teste pas</div>

<!--
Faire placer le projet de chacun : lequel des trois ? Un mélange ?
C'est exactement ce que demande le rendu individuel : justifier ce qu'on fait, et ce qu'on ne fait pas.
-->

---
codeSlide: true
---

# Ce test vaut-il son prix ?

<div class="mt-6 text-lg space-y-4">

1. Si ça casse, **que se passe-t-il** ? Un client gêné, ou de l'argent perdu ?
2. À quelle **fréquence** ce code change-t-il ?
3. Qui s'en apercevrait **sans** ce test, et au bout de combien de temps ?
4. Combien coûte-t-il à **écrire**, à **lancer**, et à **maintenir** ?

</div>

<div class="mt-8 text-lg" v-click>

Un test se paie à chaque lecture et à chaque modification, pas seulement le jour où on l'écrit.

</div>

<div class="accent-badge mt-6" v-click>Supprimer un test inutile est aussi une bonne pratique</div>
