# Histoire 8 : Le bon test n'oublie personne
> "The power of the Web is in its universality." — Tim Berners-Lee

> Point de départ : ton code de l'histoire précédente, ou le tag `histoire-7-fin`.

## Mets-toi à sa place
Tu vois très mal. La souris ne te sert à rien : tu avances au clavier.

Lance le système (`docker compose up --build` depuis `src`), ouvre http://localhost:3000, **range ta souris**, et baisse la luminosité de ton écran au minimum :
1. Démarre une partie, avec `Tab`, `Entrée` et `Espace` seulement.
2. Reviens à la liste, et rouvre ta partie.
3. Où restes-tu bloqué ? À quel moment as-tu eu envie d'abandonner ?

> C'est une mise en situation, pas une simulation fidèle : une personne concernée a ses habitudes et ses outils.

## Le concept
Rendre un site utilisable par tous, c'est l'**accessibilité**. En France, le référentiel s'appelle le [`RGAA`](https://accessibilite.numerique.gouv.fr/). Il traduit la norme internationale `WCAG` en critères à vérifier.

C'est une **caractéristique d'architecture**, comme la performance ou la sécurité. Et comme elles, elle s'abîme sans bruit : un bouton ajouté trop vite suffit. Il lui faut donc une `fitness function`, comme à la structure dans l'histoire 5 : un test qui dit, à chaque changement, si elle est encore respectée.

On va s'appuyer sur deux sortes de tests :
- [`axe`](https://playwright.dev/docs/accessibility-testing) lit la page et applique des règles. Une ligne suffit pour vérifier tout un écran.
- Un **parcours** se sert du site autrement qu'à la souris, et vérifie qu'on arrive au bout.

## Ta mission (partie 1) : demande à axe
1. Depuis `src/e2e`, installe `axe` :

```bash
npm install --save-dev @axe-core/playwright
```

2. Dans `tests/accessible.ts`, écris `verifierAccessible(page)`. Elle échoue si `axe` trouve une violation :

```ts
import { AxeBuilder } from '@axe-core/playwright'

const { violations } = await new AxeBuilder({ page })
  .withTags(['RGAAv4', 'wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa'])
  .analyze()
```

3. Soigne le message d'échec : quel élément, quelle règle, quel critère du `RGAA` ? Tout est dans `violations` (`id`, `help`, `tags`, `nodes`).
4. Dans `tests/accessibilite.spec.ts`, vérifie trois écrans, avec les `Page Objects` : le formulaire, une partie en cours, la liste des parties.
5. La liste est verte ? Vérifie ce qui était **affiché** au moment du contrôle.
6. Corrige le front, un défaut à la fois. Relance après chacun (`docker compose up --build front`).

## Ta mission (partie 2) : ce qu'axe ne voit pas
`axe` ne trouve plus rien. Reprends pourtant ton parcours sans souris : es-tu toujours bloqué ?

1. Écris un test qui rouvre une partie **au clavier**. `press('Enter')`, sur un élément trouvé par son rôle, y suffit.
2. Démarre une partie avec 0 galinette. Un message apparaît : comment une personne aveugle sait-elle qu'il est là ? Écris le test, puis corrige.

> Un lecteur d'écran lit tout seul un élément qui apparaît avec le [rôle `alert`](https://developer.mozilla.org/fr/docs/Web/Accessibility/ARIA/Reference/Roles/alert_role).

3. Relis tes `Page Objects`. Lesquels passaient par une classe `CSS` ? Peux-tu maintenant y utiliser `getByRole` ou `getByLabel` ?

### Quel sélecteur choisir ?
Prends le premier de la liste qui convient :

| | Sélecteur | Quand ? |
|---|---|---|
| 1 | `getByRole('button', { name: 'Tirer' })` | Toujours en premier : boutons, liens, titres, messages |
| 2 | `getByLabel('Galinettes')` | Un champ de formulaire |
| 3 | `getByText('Aucune partie')` | Un contenu qui n'est ni un bouton, ni un lien |
| 4 | `getByPlaceholder(...)`, `getByAltText(...)` | Un champ sans étiquette (à corriger), une image |
| 5 | `getByTestId('journal')` | En dernier recours |
| ❌ | `locator('.bouton-principal')` | À éviter : le test casse dès qu'une classe change de nom |

`getByRole` et `getByLabel` cherchent un élément par son **rôle** et son **nom**, comme un lecteur d'écran. S'ils ne trouvent pas ton bouton, lui non plus : en écrivant tes tests front ainsi, tu vérifies aussi leur accessibilité. Ils ne remplacent pas `axe`, qui voit par exemple les contrastes.

## Pour aller plus loin
- Lance un vrai lecteur d'écran (`VoiceOver` sur Mac avec `Cmd + F5`, [`NVDA`](https://www.nvda-project.org/) sous Windows), ferme les yeux, et démarre une partie.
- Réduis la fenêtre à 320 pixels de large, ou zoome à 400 %. Tout reste-t-il lisible ?

## Reflect
- Quelles autres caractéristiques du Bouchonnois n'ont aucune `fitness function` ?
- `axe` est vert. Peux-tu écrire « site accessible » en bas de la page ?
- Ton `Page Object` peinait à trouver un champ. Qui d'autre peinait ?
- Quels contrôles mettrais-tu à chaque `push` ? Lesquels resteront toujours à la main ?

## Solution
Une fois l'histoire terminée : le code et le guide étape par étape (`solution.md`, à côté de cet énoncé) sont au tag `histoire-8-fin`.
