# Histoire 8 - Le bon test n'oublie personne
Durant cette étape :
- Contrôler trois écrans avec [`axe`](https://playwright.dev/docs/accessibility-testing)
- Écrire les parcours qu'`axe` ne sait pas vérifier
- Corriger cinq défauts, et rendre les `Page Objects` plus solides

## Les cinq défauts

| Défaut | Critère du `RGAA` | Trouvé par |
|---|---|---|
| Le nombre de galinettes n'a pas d'étiquette | 11.1 | `axe` |
| Le bouton poubelle n'a pas de nom | 11.9 | `axe` |
| Blanc sur orange dans le badge « En cours » : contraste de 3,0 pour 4,5 demandés | 3.2 | `axe` |
| La carte d'une partie s'ouvre à la souris, jamais au clavier | 7.3 | un parcours |
| Un refus s'affiche sans être annoncé | 7.5 | un parcours |

## Partie 1 : demander à axe
`verifierAccessible` (`src/e2e/tests/accessible.ts`) transforme chaque violation en une ligne lisible :

```text
RGAA-11.1.1 · label · input[value="3"] : Form elements must have labels
```

🔵 `axe` ne juge que ce qui est affiché. Avec une base vide, ou des parties toutes terminées, il n'y a aucun badge « En cours », et la liste est verte pour de mauvaises raisons. Le test démarre donc sa propre partie, et attend de la voir.

Les corrections :
- `<span>Galinettes</span>` devient un `<label>` relié au champ
- le bouton poubelle reçoit un `aria-label` avec le nom du chasseur : « Retirer Dédé » dit lequel
- le texte du badge passe du blanc au vert foncé : contraste de 5,4

## Partie 2 : ce qu'axe ne voit pas
### La carte
Un `<div onClick>` est du HTML valide, `axe` n'a rien à lui reprocher. Mais `Tab` passe à côté.

🔴 Le test cherche un lien, et n'en trouve pas :

```ts
await expect(parties.lien(nouvelle.terrain)).toBeVisible()
await parties.lien(nouvelle.terrain).press('Enter')
```

🟢 Le nom du terrain devient un vrai lien. Un `::after` l'étend à toute la carte : on clique toujours n'importe où, avec un seul arrêt au clavier.

> Ajouter `tabIndex` et `onKeyDown` au `<div>` marcherait aussi, mais il faudrait réécrire ce que le navigateur fait déjà pour un lien : `Entrée`, ouvrir dans un nouvel onglet, copier l'adresse.

### Le refus
🟢 Un composant `Refus` porte `role="alert"`. Les trois pages l'utilisent.

### 🔵 Les Page Objects
| Avant | Après |
|---|---|
| `locator('.champ-court input').first()` | `getByLabel('Galinettes')` |
| `locator('.refus')` | `getByRole('alert')` |
| `carte(terrain).click()` | `lien(terrain).click()` |

Ces sélecteurs `CSS` étaient un indice : le test n'avait pas de nom à chercher, un lecteur d'écran non plus.

## Reflect
- **Peut-on écrire « site accessible » ?** Non. `axe` a vu trois défauts sur cinq ici, et une grande partie du `RGAA` se juge à la main : une image bien décrite, un ordre de lecture logique.
- **À chaque `push` ?** `axe` et un ou deux parcours, dès que le système sait démarrer dans la CI. L'essai avec un vrai lecteur d'écran reste régulier, et humain.
