# Histoire 9 - Le test généré par IA ne se croit pas sur parole
Durant cette étape :
- Générer une suite de tests avec un prompt simple, et la juger avec les outils des histoires précédentes
- Écrire un second prompt, et mesurer ce qu'il change
- Corriger un bug que nos propres tests avaient laissé passer

> Ta suite sera différente : ces mesures viennent de Claude Sonnet 5.6, en décembre 2026, avec six générations en tout. Une autre IA, ou un autre jour, donnera autre chose. La méthode, elle, reste.

## Partie 2 : juger la suite du prompt simple
Elle est dans [`suites/prompt-simple`](suites/prompt-simple).

| Question | Réponse |
|---|---|
| Ment-elle ? | Non. 100 % de couverture et 58 mutants tués sur 60. Les deux survivants remplacent `First()` par `FirstOrDefault()` : comme on a déjà vérifié que le chasseur existe, rien ne change |
| Se lit-elle ? | Plutôt oui : des noms en français, des tests courts |
| Se répète-t-elle ? | Peu. Une méthode `UnePartie(...)` à paramètres optionnels prépare les données. Pas de `Test Data Builder`, mais l'essentiel y est |
| Qu'a-t-elle oublié ? | Un nombre de balles négatif, et les homonymes |
| Valide-t-elle un bug ? | **Oui** |
| Suit-elle nos choix ? | Un fake plutôt que des mocks. Les noms suivent une autre convention |

C'est une bonne suite. Sur ces deux méthodes, celle dont on est partis dans l'histoire 1 ne tuait que 42 mutants sur 60. Il faut le dire aussi.

### Le bug validé
```csharp
// Comportement actuel : les galinettes sont vérifiées avant le statut de la partie
[InlineData(PartieStatus.Apéro)]
[InlineData(PartieStatus.Terminée)]
public void Échoue_quand_il_n_y_a_plus_de_galinettes(PartieStatus status)
```

Sur un terrain vide, un tir pendant l'apéro est refusé pour une autre raison, et ne laisse aucune trace. Le test le décrit, et il est vert.

L'IA l'avait remarqué : elle le signale dans sa réponse. Mais la réponse disparaît, et le test reste. Dans six mois, il dira à la personne qui corrige le bug qu'elle vient de casser quelque chose.

🔵 Un `golden master` fait la même chose, exprès : c'est une photo, et tout le monde le sait. Un test unitaire bien nommé se lit comme une **règle**.

### Même prompt, mêmes suites ?
Les deux générations ont 18 tests, le même score, et valident le même bug. Les noms, l'organisation et le fake sont différents. Dans une base de code, cela ferait deux styles.

## Partie 3 : le second prompt
En entier dans [`suites/prompt-enrichi/prompt.md`](suites/prompt-enrichi/prompt.md), avec la suite obtenue.

| Bloc | Pourquoi |
|---|---|
| **Ce que le métier attend** | L'IA ne peut pas deviner la règle. « Ces règles font foi, pas le code » lui dit quoi faire quand les deux se contredisent |
| **Comment** | Des ancres sémantiques, toutes vues dans le module : `Example Mapping`, `Test Data Builder`, `Fake`, `Property-Based Testing` |
| **Tu as fini quand** | Une commande à lancer, `dotnet stryker`. Elle se corrige seule au lieu de s'arrêter au premier vert |
| **Ses doutes** | Les tests rouges et les questions, dans une liste courte à relire |

### Ce qui a compté
Pour le savoir, on a aussi lancé les deux premiers blocs séparément :

| Prompt | Générations | Tests | Rouges | Mutants tués | Tir pendant l'apéro, terrain vide |
|---|---|---|---|---|---|
| Simple | 2 | 18 et 18 | 0 | 58 sur 60 | validé |
| Les ancres seules | 1 | 25 | 0 | 58 sur 60 | pas testé, mais signalé |
| Les règles seules | 1 | 20 | 2 | 42 sur 60 | **trouvé** |
| Le second prompt | 2 | 26 et 81 | 3 et 10 | 58 sur 60 | **trouvé** |

- **Le score de mutation ne voit pas la différence.** Il dit si un test surveille le code, pas s'il a raison.
- **Les ancres seules** donnent des builders, un fake et des propriétés. Mais aucun test ne couvre le bug : l'IA l'a remarqué, et demande quelle est la règle.
- **Les règles seules** trouvent le bug, avec des tests moins exigeants.
- Tous les tests rouges viennent du même bug : 10 rouges, ce n'est pas dix bugs.
- **Le nombre de tests ne dit rien** : 26 et 81 tests, pour les mêmes mutants tués et le même bug.

> Six générations, c'est une observation, pas une étude. Et on connaissait ce bug avant d'écrire la règle. Refais l'essai avec ton prompt.

### Les questions qu'elle pose
- Un chasseur inscrit avec `-1` balle peut tirer : est-ce voulu ? On avait eu besoin d'une propriété pour le voir dans l'histoire 4. Aucun test généré ne le couvre : il faut lire la réponse jusqu'au bout.
- Deux chasseurs peuvent-ils porter le même nom ?
- Un chasseur inconnu, ou un terrain vide, doit-il laisser une trace dans le journal ?

## Corriger le bug
L'`Example Mapping` dit que la partie doit être en cours. Il ne dit pas quel refus l'emporte sur un terrain vide : c'est une question pour le métier. Sa réponse : **l'apéro, c'est sacré**.

🔴 Deux tests, pour l'apéro et pour la partie terminée, sur un terrain sans galinette. Ils échouent.

🟢 On vérifie que la chasse est en cours **avant** de regarder le terrain :

```csharp
await VérifierQueLaChasseEstEnCours(partieDeChasse, chasseur);

if (partieDeChasse.Terrain.NbGalinettes == 0)
{
    throw new TasTropPicoléMonVieuxTasRienTouché();
}
```

Le `golden master` devient rouge : 8 lignes ont changé sur 32, quatre à l'apéro, quatre après la fin. Ce sont exactement celles qu'on voulait. On approuve.

🔵 Dans l'histoire 3, on l'avait approuvé **avec** le bug. Il attendait depuis, bien visible, qu'une règle dise que c'était faux.

> On garde nos tests, on n'importe pas la suite générée : elle ferait doublon. On lui a pris ce qui manquait, deux tests et des questions.

## Reflect
- **Un test vert sur un bug, pire que pas de test ?** Souvent, oui : il donne confiance, et il s'oppose à la correction.
- **Que déléguer ?** Les builders, les fakes, le déroulé des cas, la chasse aux mutants. **Que relire toujours ?** Ce que chaque test attend, avant la façon dont il le vérifie.
- **Quel code ne pas donner ?** Celui de ton entreprise ou d'un client, sans leur accord, et tout ce qui contient des secrets ou des données personnelles.
