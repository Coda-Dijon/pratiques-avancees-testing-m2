# Slides du module
Un seul deck [Slidev](https://sli.dev), dans le style du talk *Le bon chasseur, le mauvais chasseur, et le bon test*.

```bash
cd slides
npm install
npm run slides
```

## Choisir son déroulé
[`slides.md`](slides.md) enchaîne les sections, une par dossier de [`slides/`](slides). C'est le seul fichier à modifier pour changer le déroulé :
- **Changer l'ordre** : déplacer le bloc de la section
- **Sauter une section** : ajouter `hide: true` à son bloc
- **Remettre une section masquée** : enlever ce `hide: true`

```yaml
---
src: ./slides/02.le-bon-test-on-le-lit/slides.md
hide: true
---
```

Pour aller directement à une section pendant la présentation, l'adresse suffit : `/introduction`, `/exploration`, `/anatomie`, `/histoire-1` à `/histoire-9`, `/force`, `/conclusion`, `/checklist`. Elle vient du `routeAlias` de la première slide de chaque dossier.

Si une histoire est masquée, son lien dans le sommaire de l'introduction renvoie à la couverture : pense à retirer la ligne.

## Les rituels
Trois slides sont masquées par défaut dans `slides/rituels/` : une reprise sur l'histoire 1, une sur l'histoire 3, et un ticket de sortie. À afficher où elles servent, en début ou en fin de séance.

## Bon à savoir
- Les slides à bande jaune (`layout: atelier`) sont les moments où les étudiants travaillent. `lien` mène à la bonne partie de l'énoncé sur GitHub : si un titre de partie change dans l'énoncé, l'ancre est à mettre à jour
- Les slides à bande verte (`layout: correction`) suivent un atelier et montrent un court extrait du corrigé. Le code complet est dans la branche `solution`, au tag `histoire-N-fin`
- Les notes sont dans la vue présentateur (`/presenter/`) : démos, relances, plans B, et une durée indicative par atelier
- Les images sont dans `public/`, un dossier par histoire
- La vidéo de l'histoire 8 se refait avec `scripts/filmer-parcours-clavier.mjs` (mode d'emploi en tête du fichier)
