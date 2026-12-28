---
routeAlias: conclusion
codeSlide: true
---

# 9 questions à se poser devant un test

<div class="flex items-center gap-12">

<div class="flex-1 mt-2 text-lg space-y-2">

1. L'ai-je déjà vu **échouer** pour une bonne raison ?
2. Est-ce que je le **comprends** en 5 secondes ?
3. Vérifie-t-il ce qui compte, ou une liste **recopiée** à la main ?
4. Ne couvre-t-il que les valeurs auxquelles **j'ai pensé** ?
5. Qui protège la **structure** ?
6. Quand il échoue, me dit-il **où** chercher ?
7. Mon **fake** répond-il comme le vrai ?
8. Qui n'arriverait pas à **se servir** de ce qu'il déclare bon ?
9. Sa règle vient-elle du **métier**, ou du code ?

</div>

<img src="/conclusion/win.webp" class="h-72 w-auto object-contain flex-shrink-0" />

</div>

---
routeAlias: checklist
codeSlide: true
---

# Ta checklist pour lundi

<div class="grid grid-cols-2 gap-3 mt-1">

<Checklist :numero="1" titre="Mes tests mentent-ils ?">

- **Stryker** sur une seule classe importante
- Casser une ligne du métier : combien de rouges ?
- Chercher les tests **ignorés**, et ceux sans assertion
- Un `await` oublié doit casser la compilation
- Un test écrit par une **IA** : la règle est-elle la bonne ?

</Checklist>

<Checklist :numero="2" titre="Les lit-on ? Que ratent-ils ?">

- Faire lire un test à un collègue : **5 secondes**
- Un **builder** à la place du plus long `Arrange`
- Un **golden master** sur le code que personne n'ose toucher
- Une **propriété** sur un calcul ou une conversion

</Checklist>

<Checklist :numero="3" titre="Qui surveille le reste ?">

- Dessiner sa **pyramide**, avec les durées
- Une règle d'**architecture**, sur le choix le plus contourné
- Lister ses **fakes** : qui vérifie qu'ils disent vrai ?
- Lancer ses E2E **20 fois** : réparer ou supprimer les instables

</Checklist>

<Checklist :numero="4" titre="Qui ai-je oublié ?">

- Son parcours principal, **sans souris**
- **axe** sur l'écran le plus utilisé
- Remplacer un sélecteur CSS par `getByRole`
- **Écouter** son site cinq minutes, avec un lecteur d'écran

</Checklist>

</div>

<div class="flex items-center gap-6 mt-3">

<div class="accent-badge">Pas dix-sept : deux, cette semaine</div>

<a href="https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/blob/main/docs/checklist-pour-lundi.md" target="_blank" class="text-sm">La version à cocher, avec les commandes ↗</a>

</div>

<!--
La slide à prendre en photo.
Laisser 5 minutes : chacun choisit ses deux lignes, et les dit à son voisin. Qui s'engage à voix haute le fait plus souvent.
-->

---
layout: statement
---

# "Never trust a test you haven't seen fail."

Vladimir Khorikov
