---
routeAlias: histoire-6
layout: image
image: /06.le-bon-test-va-jusquau-bout/cover.webp
---

---
layout: atelier
enonce: histoires/06, partie 1
lien: 06.le-bon-test-va-jusquau-bout/enonce.md#ta-mission-partie-1--dessine-ta-pyramide
---

# Dessine ta pyramide

Après cinq histoires, quels tests avons-nous **vraiment** ?

1. Pour chaque groupe de tests : combien, en combien de temps, quel vrai code traversé, quels faux ?
2. Dessine la pyramide **de ce système**
3. Places-y aussi une propriété, un test d'approbation, une règle d'architecture, Stryker

<div class="accent-badge mt-6">Lesquels rentrent mal ?</div>

<!--
Durée indicative : 25 min, avec la mise en commun

Laisser les équipes se disputer sur « test d'intégration » : la slide suivante donne les mots.
-->

---
codeSlide: true
---

# Narrow ou broad ?

<div class="grid grid-cols-2 gap-10 mt-2">

<div>

### Narrow Integration Test

<Oignon api coeur repository="faux" class="w-full h-56" />

- Un **faux** adapter à la place de la base
- Rapide, l'échec désigne un endroit précis
- Chez nous, sur l'API : **aucun**

</div>

<div v-click>

### Broad Integration Test

<Oignon api coeur repository="vrai" base class="w-full h-56" />

- Le **vrai** adapter, face au **vrai** Postgres
- Plus lent, l'échec peut venir de partout
- Chez nous : `PartiesApiTests`

</div>

</div>

<div class="accent-badge mt-4" v-click>Vérifier un refus 400 a-t-il besoin de Postgres ?</div>

<!--
Le même `POST /parties/{id}/tirer`, des deux côtés. À gauche, `PartieDeChasseRepositoryForTests` remplacerait le repository Postgres dans l'API.
Nos tests narrow existent ailleurs : le client HTTP du front face à une fausse API, et le mapping vers les tables sans la base.

Pour aller plus loin : https://martinfowler.com/bliki/IntegrationTest.html
Chez Fowler, « broad » veut dire que tous les services sont vrais. Ici on coupe plus simplement : avec ou sans la base et le vrai adapter. Les vrais services tous ensemble, c'est l'étage du dessus.
-->

---
layout: correction
enonce: histoires/06, partie 1
---

# La pyramide du Bouchonnois

<Pyramide />

<!--
Comptes au tag `histoire-5-fin` : 95 tests en tout, dont 8 règles d'architecture, à côté de la pyramide (slide suivante).
- 17 broad : 10 PartiesApiTests, 3 JournalEnDirectTests, 3 exemples et 1 propriété sur le repository Postgres
- 6 narrow : 5 tests de api.test.ts (le vrai client, une fausse API), et la propriété sur le mapping seul
- 64 unitaires : 53 métier, 4 alerte, 7 front
- Techniques : 9 propriétés (7, 1 et 1) et 9 tests approuvés. Les autres sont des exemples.

À faire remarquer : un étage broad presque trois fois plus large que le narrow, et rien au sommet. Le dessin montre la forme idéale, les chiffres disent la réalité.
Les noms de fichiers mènent au code sur GitHub, au tag `histoire-5-fin`.

À faire remarquer : `UneDemandeInvalideEstRefusée` a besoin d'un Postgres démarré pour vérifier un 400 : pourrait-il descendre d'un étage ?
Les comptes des équipes seront différents : c'est la forme qui compte.

Représentation d'après Guilherme Ferreira : https://github.com/ythirion/ndc-porto-2022/blob/main/pyramid-clean-architecture.md
-->

---
layout: correction
enonce: histoires/06, partie 1
---

# Un étage, ou une technique ?

La pyramide répond à **une** question : combien de vrai code est traversé ?

- **Une propriété** choisit les données autrement. Elle existe à tous les étages :
  - `RetireExactementUneBalle` : unitaire, 100 cas en mémoire
  - `VersLesTablesPuisVersLeDomaineNePerdRien` : narrow, le mapping seul
  - `SauvegarderPuisRelireNePerdRien` : broad, avec un vrai Postgres
- **Un test d'approbation** compare autrement, à n'importe quel étage
- **Une règle d'architecture** lit le code compilé, sans exécuter le métier : hors de la pyramide
- **Stryker** ne teste pas le code, il teste les tests : hors de la pyramide

<div class="accent-badge mt-4">« J'ai fait du PBT » ne dit pas à quel étage</div>

<!--
Autre piège à faire remarquer : `Acceptance/ScenarioTests` porte un grand nom, mais tourne avec un faux repository. C'est un test unitaire par sa taille, un test d'acceptation par son lecteur.
-->

---
codeSlide: true
---

# Trois morceaux, tous testés

```mermaid {scale: 1.1}
flowchart LR
    front["<b>Front</b>"]:::conso -->|"les parties, les tirs, l'apéro"| api["<b>Bouchonnois.Api</b>"]:::api
    alerte["<b>Alerte.Api</b><br/>peut-on sortir sans danger ?"]:::conso -->|"la liste des parties"| api
    classDef conso fill:#f2c14e,stroke:#1b3b32,color:#10241f
    classDef api fill:#1b3b32,stroke:#10241f,color:#faf7f0
    linkStyle default stroke:#1b3b32,stroke-width:2px
```

Chacun a sa suite de tests, toute verte.

<div class="accent-badge mt-6">Qui vérifie les flèches ?</div>

---
layout: atelier
enonce: histoires/06, partie 2
lien: 06.le-bon-test-va-jusquau-bout/enonce.md#ta-mission-partie-2--qui-vérifie-les-flèches-
---

# Une petite amélioration sans risque

Dans la liste des parties, `Status` ferait plus français en `Statut`.

1. Renomme-le dans l'API, requête SQL comprise
2. Lance **tous** les tests, back et front
3. Lance le système, démarre une partie, ouvre `/alertes`

<div class="accent-badge mt-6">Peut-on sortir de chez soi ?</div>

<!--
Durée indicative : 15 min

Faire annoncer un pronostic avant de lancer : combien de tests rouges ?
Penser à annuler le changement à la fin.
-->

---
layout: correction
enonce: histoires/06, partie 2
---

# 95 tests verts, et un habitant en danger

Une partie est en cours, Dédé a 20 balles :

```json {all}
[{ "terrain": "Pitibon sur Sauldre", "statut": "EnCours", ... }]
```

L'alerte cherche `status`, ne le trouve pas, et n'en dit rien à personne :

```json
{
  "niveau": "Tranquille",
  "conseil": "Aucune chasse en cours : vous pouvez sortir sans danger"
}
```

- Les tests de l'API relisent la réponse avec **la même classe** : renommée des deux côtés
- Ceux de l'alerte et du front fabriquent **eux-mêmes** la réponse

<!--
95 : 83 tests back et 12 tests front, au tag `histoire-5-fin`. Le nombre change si le groupe a écrit d'autres tests.
-->

---
codeSlide: true
---

# Première idée : tout démarrer

Un vrai navigateur, devant le vrai système.

```ts {all|2|4-5|7}
test('commander un livre', async ({ page }) => {
  await page.goto('/')

  await page.getByRole('link', { name: 'Le Petit Prince' }).click()
  await page.getByRole('button', { name: 'Ajouter au panier' }).click()

  await expect(page.getByText('1 article')).toBeVisible()
})
```

<div class="mt-6 text-lg space-y-2">

- On cherche les éléments comme un utilisateur : par leur **rôle** et leur **nom**
- `expect` **réessaie** jusqu'à ce que l'effet apparaisse, pendant 5 secondes

</div>

<a href="https://playwright.dev/docs/test-assertions" target="_blank" class="link-preview link-preview-sm mt-4 w-fit">
  <div class="link-preview-title">Playwright</div>
  <div class="link-preview-url">playwright.dev</div>
</a>

---
codeSlide: true
---

# Page Object Model

<div class="grid grid-cols-2 gap-8 mt-4">

<div>

### Le Page Object sait **comment**

```ts
class CataloguePage {
  constructor(private page: Page) {}

  async ajouterAuPanier(titre: string) {
    await this.page
      .getByRole('link', { name: titre }).click()
    await this.page
      .getByRole('button', { name: 'Ajouter' })
      .click()
  }
}
```

</div>

<div>

### Le test dit **quoi**

```ts
await catalogue.ajouterAuPanier('Le Petit Prince')

await expect(catalogue.panier)
  .toHaveText('1 article')
```

<div class="mt-6">

L'écran change ? Un seul fichier à corriger.

Les vérifications restent dans le test.

</div>

</div>

</div>

<div class="accent-badge mt-6">Un Test Data Builder, mais pour un écran</div>

---
layout: atelier
enonce: histoires/06, partie 3
lien: 06.le-bon-test-va-jusquau-bout/enonce.md#ta-mission-partie-3--un-test-dun-bout-à-lautre
---

# Un test, d'un bout à l'autre

Les `Page Objects` sont prêts, dans `src/e2e/pages`.

1. Un **seul** parcours : démarrer, retrouver la partie dans la liste, tirer sur une galinette
2. Il traverse les deux flèches : `/alertes` annonce un danger
3. Vert ? Lance-le dix fois :

```bash
npx playwright test --repeat-each=10 --workers=4
```

<div class="accent-badge mt-4">Jamais d'attente fixe</div>

<!--
Durée indicative : 40 min

Faire lancer `npx playwright install chromium` dès le début de la séance.
Un piège attend les équipes : retourner à la liste juste après avoir démarré la partie. Le laisser venir, c'est le sujet de la correction.
-->

---
layout: correction
enonce: histoires/06, partie 3
---

# Un seul parcours, deux flèches

```ts
const terrain = `Pitibon sur Sauldre ${crypto.randomUUID()}`

const formulaire = await (await new PartiesPage(page).ouvrir()).nouvellePartie()
const nouvelle = await formulaire.demarrer({ terrain, galinettes: 3, chasseurs: [{ nom: 'Dédé', balles: 20 }] })
await expect(nouvelle.titre).toHaveText(terrain)

const parties = await new PartiesPage(page).ouvrir()
await expect(parties.statut(terrain)).toHaveText('En cours')

const partie = await parties.consulter(terrain)
await partie.tirerSurUneGalinette('Dédé')
await expect(partie.chasseur('Dédé')).toContainText('19 balles, 1 galinette')

await expect.poll(async () => (await (await request.get(ALERTES)).json()).niveau).toBe('Danger')
```

La base est partagée et jamais vidée : un terrain à nous évite de tomber sur la partie d'un autre.

---
layout: correction
enonce: histoires/06, partie 3
---

# Rouge de temps en temps, sans aucun bug

```diff
- await formulaire.demarrer({ terrain, ... })
+ const nouvelle = await formulaire.demarrer({ terrain, ... })
+ await expect(nouvelle.titre).toHaveText(terrain)

  const parties = await new PartiesPage(page).ouvrir()
```

Sans l'attente, le navigateur quitte la page **avant** la réponse de l'API : la partie n'existe pas encore.

- Un humain ne va jamais aussi vite : le test invente une panne
- Attendre un **effet visible**, jamais une durée
- Seul et bien chaud, il passe toujours. À froid, ou à quatre en parallèle, il casse

<div class="accent-badge mt-6">Un test instable apprend à l'équipe à ignorer le rouge</div>

<!--
Mesuré sur un Mac, sans l'attente : 2 échecs sur 3 aux tout premiers lancements, 0 sur 15 ensuite, 2 sur 15 avec quatre navigateurs en parallèle.
Le taux dépend de la machine et de la charge : demander aux équipes leur propre chiffre.
D'où le test « vert chez moi, rouge en CI ».
-->

---
layout: atelier
enonce: histoires/06, partie 4
lien: 06.le-bon-test-va-jusquau-bout/enonce.md#ta-mission-partie-4--casse-et-enquête
---

# Casse, et enquête

L'un casse, l'autre enquête **sans regarder le code modifié**.

- Le renommage de `Status`
- L'API arrêtée : `docker compose stop api`
- L'alerte arrêtée : `docker compose stop alerte`

Avec le **seul** message d'échec : quel service est en faute ? Qui prévenir ?

<div class="accent-badge mt-6">Chronomètre : du changement au message rouge</div>

<!--
Durée indicative : 20 min
-->

---
layout: correction
enonce: histoires/06, partie 4
---

# Trois pannes, un seul message utile

| Panne | Ce que dit le test |
|---|---|
| `Status` renommé dans l'API | `element(s) not found`, et une capture d'écran **blanche** |
| API arrêtée | attendu « Pitibon sur Sauldre », reçu « Démarrer une partie » |
| Alerte arrêtée | `GET /alertes : ECONNREFUSED` |

- Le renommage s'est vu dans le **front**, alors que la cause est dans l'**API**
- Le test s'arrête au premier échec : il ne dit **jamais** que l'alerte ment
- Reconstruire, redémarrer, attendre 5 secondes que rien ne vienne

<div class="accent-badge mt-4">Il dit qu'il y a un problème, pas où, ni chez qui</div>

---
codeSlide: true
---

# Le prix du dernier étage

<PrixDuBoutEnBout />

<div class="accent-badge mt-4">On en garde peu : les parcours dont la panne coûte vraiment cher</div>

<!--
Mesures faites sur un Mac, images Docker et compilation déjà en cache.
- 4 s et 16 s : médiane de trois essais. On modifie un fichier du domaine, puis on compile, on démarre ce qu'il faut et on lance. Le test seul prend 3 s sur les 16.
- La première construction des images est bien plus longue, et en CI il n'y a souvent pas de cache.
- 3 rouges sur 20 : quatre navigateurs en parallèle, sans l'attente de la correction précédente. Avec elle, 30 verts sur 30.
- Les trois pannes sont celles de l'atelier.
-->

---
codeSlide: true
---

# La pyramide a son sommet

<Pyramide sommet />

<div class="accent-badge mt-3">Un seul test suffit pour vérifier les deux flèches</div>

<!--
Comparer avec la pyramide du début : un seul test en plus, tout le reste est identique.

Les temps, à gauche : médiane de trois essais sur un Mac, code déjà compilé et images déjà construites, avec ce qu'il faut démarrer.
- Bout en bout : 9 s, dont 3 s pour le test. Le reste démarre les quatre services.
- Broad : 9 s, dont 3 s pour les 17 tests. Le reste démarre Postgres.
- Narrow : 1,4 s, presque tout dans la propriété sur le mapping. Unitaire : 0,8 s.
- Les 16 s de la slide précédente comptent aussi la compilation et la reconstruction de l'image, après un changement.
Question à poser : ajouter dix tests de bout en bout, qu'est-ce que ça changerait au temps de feedback ? Et à la confiance ?
Le lien du sommet mène au tag `histoire-6-fin`.
-->

---
layout: section
---

# Débrief

- Un E2E vert rassure plus que tout autre test. Pourquoi un E2E rouge en apprend-il si peu ?
- Une équipe relance ses E2E rouges « au cas où » : que vaut encore sa suite ?
- Un site de démonstration et un site de paiement ont-ils la même pyramide ?

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-6 text-lg space-y-3">

- « Test d'intégration » ne suffit pas : **narrow** ou **broad** ?
- Un étage de la pyramide n'est pas une **technique**
- Un E2E vérifie les flèches, mais **tard**, et sans dire **qui** a cassé
- On en garde peu, sur les parcours qui comptent

</div>

<div class="accent-badge mt-10">Et si on pouvait vérifier une flèche sans tout démarrer ?</div>
