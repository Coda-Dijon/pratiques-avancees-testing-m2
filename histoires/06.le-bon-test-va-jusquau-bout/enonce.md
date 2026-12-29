# Histoire 6 : Le bon test va jusqu'au bout
> "Write tests. Not too many. Mostly integration." — Guillermo Rauch

> Point de départ : ton code de l'histoire précédente, ou le tag `histoire-5-fin`.
> Dans les deux cas, il te faut aussi le dossier `src/e2e` : s'il te manque, récupère-le avec `git checkout origin/main -- src/e2e`.

## Beaucoup de tests, mais lesquels ?
Depuis cinq histoires, tu ajoutes des tests : des exemples, des scénarios, des approbations, des propriétés, des règles d'architecture. Avant d'en écrire un de plus, regarde ce que tu as déjà.

## Ta mission (partie 1) : dessine ta pyramide
1. Parcours les quatre projets de tests de `src/back`, et les tests de `src/front`. Pour chaque groupe de tests, note :

| Tests | Combien ? | Combien de temps ? | Quel vrai code est traversé ? | Qu'est-ce qui est remplacé par un faux ? |
|---|---|---|---|---|
| `Bouchonnois.Tests/Unit` | | | | |
| `Bouchonnois.Tests/Acceptance` | | | | |
| `PostgresPartieDeChasseRepositoryTests` | | | | |
| `PartiesApiTests` | | | | |
| ... | | | | |

2. Sur une feuille, dessine la pyramide **de ce système** : les tests les plus petits en bas, les plus larges en haut. La largeur d'un étage correspond au nombre de tests.
3. Essaie d'y placer aussi :
   - une propriété (`RetireExactementUneBalle`, puis `SauvegarderPuisRelireNePerdRien`)
   - un test d'approbation
   - une règle d'architecture
   - `Stryker`
4. Lesquels rentrent mal ? Pourquoi ?

## Le concept : petits, étroits, larges
Le mot « test d'intégration » désigne deux choses très différentes. Dans ce module, on les sépare ainsi :

- **Narrow Integration Test** (étroit) : on teste un adapter **sans la base**. Un faux prend la place du vrai voisin : un repository en mémoire, un `fetch` remplacé.
- **Broad Integration Test** (large) : on teste avec **le vrai adapter et la vraie base**.

Au-dessus, le test **de bout en bout** démarre tous les services et passe par un vrai navigateur.

Quand on dit « les tests d'intégration sont lents et fragiles », on parle presque toujours des seconds.

> Ces mots viennent de Martin Fowler : [Integration Test](https://martinfowler.com/bliki/IntegrationTest.html). Chez lui, `broad` va plus loin : **tous** les services y sont vrais. Mettez-vous d'accord sur un sens dans l'équipe, et gardez-le.

Reprends ta pyramide : quels tests sont `narrow` ? Lesquels sont `broad` ? Un test `broad` pourrait-il descendre d'un étage ?

### Un niveau, ou une technique ?
La pyramide répond à **une** question : *quelle quantité de vrai code ce test traverse-t-il ?* Les autres mots répondent à d'autres questions :

| Question | Réponses possibles |
|---|---|
| Quelle quantité de vrai code ? | unitaire, intégration `narrow`, intégration `broad`, bout en bout |
| D'où viennent les données ? | des exemples choisis, un générateur |
| À quoi compare-t-on ? | une assertion, un fichier approuvé |
| Exécute-t-on seulement le code ? | oui, ou on lit sa structure |

## Ta mission (partie 2) : qui vérifie les flèches ?

```mermaid
flowchart LR
    front["<b>Front</b><br/>src/front"] -->|"HTTP"| api["<b>Bouchonnois.Api</b>"]
    alerte["<b>Alerte.Api</b><br/>peut-on sortir sans danger ?"] -->|"GET /parties"| api
```

L'équipe de l'API trouve que `Status`, dans la liste des parties, ferait plus français en `Statut`.

1. Dans `IPartieDeChasseQueryRepository.cs`, renomme `Status` en `Statut` dans `RésuméDePartie`. Dans la requête SQL de `PostgresPartieDeChasseQueryRepository.cs`, écris `p.status AS Statut`.
2. Lance **tous** les tests, back et front. Combien deviennent rouges ?
3. Lance le système (`docker compose up --build` depuis `src`), démarre une partie, puis ouvre http://localhost:8081/alertes et http://localhost:3000. Que voit un habitant ? Un chasseur ?
4. Pour chaque suite de tests, trouve pourquoi elle n'a rien vu.
5. Annule ton changement.

## Ta mission (partie 3) : un test, d'un bout à l'autre
On va piloter un vrai navigateur, devant le vrai système, avec [`Playwright`](https://playwright.dev/).

Le dossier `src/e2e` contient déjà la configuration et trois `Page Objects` : `PartiesPage`, `DemarrerPage` et `PartiePage`. Un [`Page Object`](https://playwright.dev/docs/pom) sait **comment** se servir d'un écran (quel bouton, quel champ). Le test, lui, raconte **ce que fait** l'utilisateur, et vérifie.

1. Redémarre le système sans ton changement : `docker compose up --build` depuis `src`.
2. Installe `Playwright`, depuis `src/e2e` :

```bash
npm ci
npx playwright install chromium
```

3. Lis les trois `Page Objects`. Qu'y trouves-tu ? Que n'y trouves-tu **pas** ?
4. Choisis **un seul** parcours, celui dont la panne coûterait le plus cher. Il doit traverser les deux flèches :
   - on démarre une partie, on la retrouve dans la liste, on tire sur une galinette
   - `GET http://localhost:8081/alertes` annonce un danger (la fixture `request` de `Playwright` sait appeler une API)
5. Écris-le dans `src/e2e/tests/partie-de-chasse.spec.ts`, en commençant par :

```ts
import { expect, test } from '@playwright/test'
import { PartiesPage } from '../pages/PartiesPage'

test('une partie de chasse', async ({ page, request }) => {
```

6. Il est vert ? Lance-le dix fois, à quatre en parallèle : `npx playwright test --repeat-each=10 --workers=4`. Toujours vert ? Et juste après un redémarrage du système ?
7. La base n'est jamais vidée. Que se passe-t-il si une ancienne partie porte le même nom de terrain ?

> ⚠️ Pas de `waitForTimeout`. Une durée fixe est trop courte un jour sur dix, et trop longue les neuf autres. Attends un **effet visible** : `await expect(...)` réessaie jusqu'à ce qu'il apparaisse.

## Ta mission (partie 4) : casse, et enquête
Travaillez à deux : l'un casse, l'autre enquête **sans regarder le code modifié**.

1. Choisis une panne, relance le système, puis le test :
   - le renommage de la partie 2
   - l'API arrêtée : `docker compose stop api`
   - l'alerte arrêtée : `docker compose stop alerte`
2. Pour chacune, l'enquêteur répond **à partir du seul message d'échec** : quel service est en faute ? Qui faut-il prévenir ?
3. Ouvre ensuite la trace (`npx playwright show-report`). Combien de temps pour trouver la vraie cause ?
4. Avec le renommage, le test t'a-t-il dit que l'alerte mentait aux habitants ?
5. Chronomètre : le temps entre le changement du code et le message rouge. Compare avec `Bouchonnois.Tests`.
6. Ajoute ce test au sommet de ta pyramide. Combien d'autres mettrais-tu à côté ?

## Pour aller plus loin
- Lance `npx playwright test --ui`, et remonte le temps dans ton scénario.
- Que faudrait-il pour que ce test tourne à chaque `push` ? Et pour qu'il tourne contre la production ?

## Reflect
- Un E2E vert rassure plus que n'importe quel autre test. Un E2E rouge apprend moins que n'importe quel autre. Pourquoi ?
- Une équipe relance ses E2E rouges « au cas où ». Que vaut encore sa suite ?
- Un site de démonstration et un site de paiement ont-ils la même pyramide ?
- Peut-on vérifier les flèches **sans** tout démarrer ?

## Solution
Une fois l'histoire terminée : le code et le guide étape par étape (`solution.md`, à côté de cet énoncé) sont au tag `histoire-6-fin`.
