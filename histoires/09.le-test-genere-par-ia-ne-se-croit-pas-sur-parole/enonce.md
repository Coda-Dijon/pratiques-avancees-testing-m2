# Histoire 9 : Le test généré par IA ne se croit pas sur parole
> "Testing shows the presence, not the absence of bugs." — Edsger W. Dijkstra

> Point de départ : le code de `main`, sans aucun test. Le script de la partie 1 te le prépare, à côté de ton dépôt.

## Le symptôme
Tu demandes des tests à une IA. Une minute plus tard, tout est vert, bien rangé, bien nommé.

Tu les gardes ? Pour quelle raison ?

## Le concept
Un test compare ce que fait le code à ce qu'il **devrait** faire. Une IA à qui tu ne donnes que le code ne connaît que la première moitié. L'autre, elle la devine.

Tu as maintenant de quoi juger une suite de tests, qu'elle vienne d'une IA, d'un collègue ou de toi.

## Ta mission (partie 1) : génère
1. Mets `main` à jour (`git fetch`), puis prépare un dossier **hors du dépôt**. L'IA n'y verra ni nos tests, ni les corrigés :

```bash
sh histoires/09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/preparer.sh ../bouchonnois-ia
```

2. Ouvre ce dossier avec ton IA, et donne-lui ce prompt, le même pour tout le monde :

```text
Écris les tests unitaires de `Tirer` et `TirerSurUneGalinette`, dans `PartieDeChasseService`.
```

3. Ne retouche rien. Lis la suite pendant deux minutes, et donne-lui une **note sur 10**. Garde-la pour plus tard.

> Pas d'IA sous la main ? Ajoute `prompt-simple` à la fin de la commande : tu auras une suite générée avec ce prompt.

## Ta mission (partie 2) : juge
Échange ta suite avec celle d'un autre binôme, et réponds avec des **preuves** :

| Question | Comment le savoir |
|---|---|
| Ment-elle ? | `dotnet stryker --open-report` depuis `Bouchonnois.Tests`. Lis les mutants des deux méthodes : le score affiché compte aussi tout le reste du service |
| Se lit-elle ? | Un test au hasard, 5 secondes. Que vérifie-t-il ? |
| Se répète-t-elle ? | Combien de tests à modifier si le constructeur de `Chasseur` change ? |
| Qu'a-t-elle oublié ? | Reprends les règles de l'[`Example Mapping`](../../example-mapping/example-mapping.webp) et les valeurs de l'histoire 4 |
| Valide-t-elle un bug ? | Cherche un test **vert** qui décrit un comportement que tu refuserais |
| Suit-elle nos choix ? | Nommage, builders, fake ou mocks |

Puis, tous ensemble :
- Quelle note donnes-tu maintenant ?
- Le prompt était le même. Les suites aussi ?

## Ta mission (partie 3) : améliore le prompt
Prépare un nouveau dossier, écris un meilleur prompt, relance, et reprends la grille. Choisis dans cette liste :

- **Donne les règles du métier**, et dis qui a raison quand le code les contredit.
- **Pose des ancres sémantiques.** Un [`semantic anchor`](https://llm-coding.github.io/Semantic-Anchors/) est le nom précis d'une pratique bien documentée : « Test Data Builder (Nat Pryce) » en dit plus long que « des données de test lisibles ». Pour vérifier que ton IA le connaît, demande-lui à quels concepts elle l'associe.
- **Montre un exemple** : un de tes tests, dont tu es fier.
- **Fais lister les cas** avant d'écrire le moindre test, et relis cette liste. C'est là que ton temps est le plus utile.
- **Donne une fin vérifiable** : une commande à lancer, pas « des tests de qualité ».
- **Demande ses doutes** : ce qu'elle a supposé, et les questions à poser au métier.

Compare les deux suites avec la grille. Qu'est-ce qui a changé ? Qu'est-ce qui n'a **pas** changé ?

> Pas d'IA ? Écris quand même ton prompt. Compare-le ensuite à `suites/prompt-enrichi/prompt.md`, et prépare la suite `prompt-enrichi`.

## Pour aller plus loin
- Enlève une partie de ton prompt et relance : laquelle comptait vraiment ?
- Relance deux fois le même prompt. Qu'est-ce qui reste stable ?
- Fais juger la suite par une seconde IA, avec la grille. Trouve-t-elle ce que tu as trouvé ?

## Reflect
- Un test vert qui décrit un bug : est-ce mieux, ou pire, que pas de test du tout ?
- Qui a écrit la règle métier : toi, l'IA, ou le code ?
- Que peux-tu déléguer sans risque ? Que relis-tu toujours ?
- Quel code n'as-tu pas le droit de donner à une IA ?

## Solution
Une fois l'histoire terminée : le code et le guide étape par étape (`solution.md`, à côté de cet énoncé) sont au tag `histoire-9-fin`.
