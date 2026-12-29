# Évaluation : et dans ton projet ?
Pendant le module, tu as fait parler les tests du Bouchonnois. Maintenant, c'est au tour des tiens.

> Audite les tests d'un de **tes** projets, propose une meilleure stratégie, et commence à l'appliquer.

| | |
|---|---|
| **Qui** | Individuel |
| **Quoi** | Un document `STRATEGIE.md`, des tests, une présentation de 5 minutes |
| **IA** | Autorisée |
| **Note** | Sur 20, barème en bas de page |

## Choisis ton projet
- Tu y as contribué, et tu sais lancer ses tests
- Il contient de vraies règles métier, pas seulement des écrans ou de la configuration
- Tous les langages sont acceptés : les concepts du cours existent ailleurs qu'en C#
- **Projet de groupe** : possible. L'audit, la stratégie et les tests que tu rends sont les tiens
- **Projet d'entreprise** : seulement avec l'accord de ton entreprise pour partager le code avec ton enseignant. Sinon, prends-en un autre

Ton projet n'a presque pas de tests ? Tu peux le choisir quand même. On note ton diagnostic et tes choix, pas l'état du projet au départ.

## 1. Audite l'existant
Dessine la **pyramide actuelle** de ton projet. Pour chaque étage :

- le **nombre** de tests
- le **temps** d'exécution, mesuré et non estimé : un étage à la fois, trois essais, garde celui du milieu. Dis ce que ce temps comprend (compilation, démarrage de la base...)
- ce que les tests traversent vraiment

Un étage vide se dessine aussi.

`Narrow` et `broad` sont deux étages de **tests d'intégration** : sans le vrai voisin, ou avec lui ([histoire 6](../histoires/06.le-bon-test-va-jusquau-bout/enonce.md)).

Voici un modèle à copier dans `STRATEGIE.md`. Tu peux aussi la dessiner avec l'outil de ton choix, si on y lit les mêmes informations.

````markdown
```
                /\
               /  \
              /E2E \
             /  …   \                   … s
            /________\
           /  Broad   \
          /Integration \
         /   … tests    \               … s
        /________________\
       /      Narrow      \
      /    Integration     \
     /       … tests        \           … s
    /________________________\
   /                          \
  /          Unitaire          \
 /           … tests            \       … s
/________________________________\
```

| Étage | Tests | Temps | Ce que le temps comprend | Ce que les tests traversent |
|---|---|---|---|---|
| Bout en bout | … | … s | … | … |
| Broad Integration Tests | … | … s | … | … |
| Narrow Integration Tests | … | … s | … | … |
| Unitaire | … | … s | … | … |

Hors de la pyramide : …
````

Et rempli, pour le Bouchonnois à la fin de l'histoire 6 :

| Étage | Tests | Temps | Ce que le temps comprend | Ce que les tests traversent |
|---|---|---|---|---|
| Bout en bout | 1 | 9 s | le démarrage des quatre services | tout : front, API, Alerte, Postgres |
| Broad Integration Tests | 17 | 9 s | le démarrage de Postgres | l'API, le métier, le vrai Postgres |
| Narrow Integration Tests | 6 | 1,4 s | les tests seuls | le client HTTP du front, ou le mapping vers les tables |
| Unitaire | 64 | 0,8 s | les tests seuls | le métier, avec un fake repository |

Hors de la pyramide : le Mutation Testing et les 8 règles d'architecture.

Puis cherche ce que valent ces tests. Sont-ils lisibles ? Voient-ils quand le code casse ? Sont-ils stables ? Appuie chaque constat sur un **fait** de ton projet : un mutant survivant, une ligne cassée sans aucun test rouge, un test que personne ne comprend...

La [checklist](../docs/checklist-pour-lundi.md) t'aide à savoir où regarder.

## 2. Propose une stratégie plus adaptée
Pars des **risques**, jamais des outils :

1. Qu'est-ce qui ferait vraiment mal si ça cassait ? Classe trois à cinq risques
2. Pour chacun, quel type de test, à quel étage ? Ou pourquoi aucun
3. Dessine la **pyramide cible**, avec le même modèle : les nombres et les temps deviennent des objectifs
4. À quel moment lancer chaque étage : avant le push, à chaque push, avant de livrer ?
5. Qu'est-ce que tu choisis de **ne pas tester**, et pourquoi ?

## 3. Commence à l'appliquer
Corrige ou ajoute des tests, en commençant par ce qui réduit le plus gros risque :

- utilise **au moins deux concepts** vus en cours, là où ils répondent à un problème de ton audit
- **corrige au moins un test existant**, s'il y en a
- fais **échouer** chaque test au moins une fois, et dis comment
- montre l'effet : la pyramide, les temps ou les mutants, avant et après

| Le problème | Le concept |
|---|---|
| Les tests sont verts, mais ne voient rien | [Mutation Testing](../histoires/01.le-bon-test-ne-ment-pas/enonce.md) |
| On ne comprend pas ce que le test vérifie | [Test Data Builders, assertions métier](../histoires/02.le-bon-test-on-le-lit/enonce.md) |
| Personne n'ose toucher à ce code | [Approval Testing](../histoires/03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md) |
| On ne teste que les valeurs auxquelles on a pensé | [Property-Based Testing](../histoires/04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md) |
| L'architecture se dégrade sans bruit | [Fitness functions](../histoires/05.le-bon-test-protege-larchitecture/enonce.md) |
| Tout marche, sauf une fois assemblé | [Tests de bout en bout](../histoires/06.le-bon-test-va-jusquau-bout/enonce.md) |
| L'API d'à côté change sans prévenir | [Contrats](../histoires/07.le-bon-test-tient-parole/enonce.md) |
| Quelqu'un ne peut pas s'en servir | [Accessibilité](../histoires/08.le-bon-test-noublie-personne/enonce.md) |

Deux concepts bien choisis valent mieux que six posés pour cocher des cases.

## 4. Présente en 5 minutes
Suivies de quelques questions, sur ton code ouvert à l'écran.

- **1 min** : le projet, et ce qui ferait mal si ça cassait
- **2 min** : la pyramide actuelle avec ses temps, et ta plus grosse surprise
- **2 min** : la pyramide cible, et un test dont tu es fier

À 5 minutes, on s'arrête : choisis ce que tu montres.

## Et l'IA ?
Tu peux t'en servir partout. Tu restes responsable de ce que tu rends :

- tu sais **expliquer chaque test** et chaque choix, sans elle
- tu relis ses tests comme à l'[histoire 9](../histoires/09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/enonce.md) : la règle vient-elle du métier, ou du code ?
- tu dis dans `STRATEGIE.md` où elle t'a aidé, et une chose que tu as refusée ou corrigée
- tu ne lui donnes pas de code d'entreprise sans accord

## Ce que tu rends
Le lien vers ton dépôt, accessible à ton enseignant, avec :

- tes tests, dans des **commits séparés** du reste, ou une pull request
- `STRATEGIE.md` à la racine, 2 à 3 pages, sur ce modèle :

```markdown
# Stratégie de test : <projet>
Le projet en trois lignes, ma part dedans, et la commande pour lancer les tests de chaque étage.

## L'existant
La pyramide actuelle (modèle dans l'énoncé), et comment j'ai mesuré les temps.
Mes constats, chacun avec son fait.

## La stratégie
Les risques, du plus grave au moins grave.
La pyramide cible, et quand chaque étage se lance.
Ce que je ne teste pas, et pourquoi.

## Ce que j'ai changé
Pour chaque test : le problème, le concept, comment je l'ai vu échouer, le lien vers le commit.
L'effet, avant et après.

## L'IA
Où elle m'a aidé, et ce que j'ai refusé ou corrigé.
```

La date de rendu et l'ordre de passage sont donnés par ton enseignant.

---

## Barème
**Total : 20 points**

### 1. Audit de l'existant - 6 points

| Critère | Points | Tous les points | La moitié |
|---|---|---|---|
| Pyramide actuelle | 1,5 | Tous les étages, même vides, avec leur nombre de tests. Chaque test est au bon étage | Des tests mal classés, ou un étage oublié |
| Temps d'exécution | 1,5 | Mesurés par étage. On sait comment, et ce qu'ils comprennent | Un seul temps global, ou aucune explication |
| Qualité des tests | 2 | Plusieurs constats (lisibilité, détection, stabilité), chacun appuyé sur un fait du projet | Des constats justes, mais sans fait pour les appuyer |
| Diagnostic | 1 | Le problème le plus important est nommé, et on comprend pourquoi c'est lui | Une liste de défauts, sans priorité |

### 2. Stratégie proposée - 5 points

| Critère | Points | Tous les points | La moitié |
|---|---|---|---|
| Les risques d'abord | 1,5 | Des risques propres au projet, classés, chacun relié à une réponse | Des risques qui iraient à n'importe quel projet |
| Pyramide cible | 1,5 | Réaliste pour ce projet, et l'écart avec l'actuelle est expliqué | Une pyramide idéale, sans lien avec l'audit |
| Moment d'exécution | 0,5 | Chaque étage a son moment, cohérent avec son temps | Tout se lance au même moment, sans justification |
| Ce qu'on ne teste pas | 1,5 | Des renoncements assumés, justifiés par le risque ou par le coût | Des renoncements cités, mais pas justifiés |

### 3. Tests corrigés et ajoutés - 6 points

| Critère | Points | Tous les points | La moitié |
|---|---|---|---|
| Choix des concepts | 2 | Au moins deux concepts du cours, chacun répond à un problème de l'audit | Un seul concept, ou des concepts posés sans besoin |
| Des tests qui détectent | 2 | Chaque test a été vu en échec, et vérifie une règle du métier | Des tests verts, sans rien qui montre qu'ils peuvent échouer |
| Lisibilité | 1 | On comprend chaque test en quelques secondes : nom, données utiles, assertion | L'intention se devine, noyée dans les détails |
| Effet mesuré | 1 | Une comparaison avant et après, en chiffres | Un effet annoncé, mais pas mesuré |

### 4. Présentation - 3 points

| Critère | Points | Tous les points | La moitié |
|---|---|---|---|
| Clarté | 1 | L'essentiel est dit en 5 minutes, les deux pyramides sont montrées | Trop long, ou l'essentiel manque |
| Choix défendus | 1 | Les questions sur la stratégie trouvent une réponse argumentée | Des réponses générales, sans lien avec le projet |
| Maîtrise du code rendu | 1 | Chaque test montré est expliqué sans aide, IA comprise | Des parties du code rendu restent inexpliquées |

### Malus
| Malus | Points |
|---|---|
| Les commandes données ne permettent pas de lancer les tests | -2 |

Un critère absent du rendu vaut 0. Un projet sans aucun test au départ n'est pas pénalisé : la « qualité des tests » se note alors sur la façon dont le projet est vérifié aujourd'hui, et sur ce que cela laisse passer.
