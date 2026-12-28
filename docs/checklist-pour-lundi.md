# Ta checklist pour lundi
Dix-sept vérifications à faire dans **ta** base de tests. Chacune commence petit : une classe, un test, un écran.

N'en choisis que **deux** cette semaine, et montre ce que tu as trouvé à ton équipe.

## 1. Mes tests mentent-ils ?
- [ ] **Lancer `Stryker` sur une seule classe importante**, et lire les mutants survivants. [Histoire 1](../histoires/01.le-bon-test-ne-ment-pas/enonce.md)

```bash
dotnet tool install -g dotnet-stryker
dotnet stryker --mutate "**/MaClasse.cs"    # depuis le projet de tests
```

- [ ] **Casser une ligne du métier**, à la main. Combien de tests deviennent rouges ? Zéro : personne ne surveille cette ligne. Cinquante : ils vérifient tous la même chose.
- [ ] **Chercher les tests ignorés**, et ceux qui n'ont aucune assertion. Les réparer, ou les supprimer.

```bash
grep -rnE "Skip ?=" --include="*.cs" .
grep -rnE "\.(skip|only|todo)\(" --include="*.test.ts*" --include="*.spec.ts*" --exclude-dir=node_modules .
```

- [ ] **Faire échouer la compilation quand un `await` est oublié** : sans lui, le test est vert sans avoir rien vérifié. Le compilateur seul ne suffit pas : son avertissement `CS4014` ne sort que dans une méthode `async`.

```bash
dotnet add package Microsoft.VisualStudio.Threading.Analyzers
```

```xml
<WarningsAsErrors>$(WarningsAsErrors);CS4014;VSTHRD110</WarningsAsErrors>
```

- [ ] **Relire un test généré par IA sans regarder le code.** La règle qu'il décrit est-elle celle du métier ? Un test vert peut décrire un bug. [Histoire 9](../histoires/09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/enonce.md)

## 2. Les lit-on ? Que ratent-ils ?
- [ ] **Faire lire un test à un collègue.** Après 5 secondes, que dit-il que ce test vérifie ? [Histoire 2](../histoires/02.le-bon-test-on-le-lit/enonce.md)
- [ ] **Remplacer le plus long `Arrange`** par un `Test Data Builder`, qui ne montre que ce qui compte.
- [ ] **Poser un golden master** sur le code que personne n'ose toucher, avant de le modifier. [Histoire 3](../histoires/03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md)
- [ ] **Écrire une propriété** sur un calcul ou une conversion : un aller-retour est souvent le plus facile pour commencer. [Histoire 4](../histoires/04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md)

## 3. Qui surveille le reste ?
- [ ] **Dessiner sa pyramide** : combien de tests par étage, et combien de temps chacun prend. [Histoire 6](../histoires/06.le-bon-test-va-jusquau-bout/enonce.md)
- [ ] **Écrire une règle d'architecture**, sur le choix que l'équipe rappelle le plus souvent en revue. [Histoire 5](../histoires/05.le-bon-test-protege-larchitecture/enonce.md)
- [ ] **Lister ses fakes d'API écrits à la main.** Pour chacun : qui serait prévenu si la vraie API changeait ? [Histoire 7](../histoires/07.le-bon-test-tient-parole/enonce.md)
- [ ] **Lancer ses tests de bout en bout 20 fois.** Les instables, on les répare ou on les supprime : un test rouge une fois sur vingt apprend à l'équipe à relancer sans regarder.

```bash
npx playwright test --repeat-each=20
```

## 4. Qui ai-je oublié ?
- [ ] **Faire son parcours principal sans souris**, avec `Tab`, `Entrée` et `Espace`. [Histoire 8](../histoires/08.le-bon-test-noublie-personne/enonce.md)
- [ ] **Passer `axe` sur l'écran le plus utilisé**, avec `@axe-core/playwright`.
- [ ] **Remplacer un sélecteur `CSS` par `getByRole` ou `getByLabel`.** Impossible ? Un lecteur d'écran a le même problème.
- [ ] **Écouter son site cinq minutes** avec un lecteur d'écran : `VoiceOver` sur Mac (`Cmd + F5`), [`NVDA`](https://www.nvda-project.org/) sous Windows.

## Et après ?
Garde ce qui a servi, note ce que tu as trouvé, et choisis deux autres lignes la semaine suivante.
