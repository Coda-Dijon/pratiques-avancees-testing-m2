# L'intégration continue

Le but : savoir en quelques minutes si un changement casse quelque chose, sans payer à chaque push ce qui peut attendre.

```mermaid
flowchart LR
    subgraph poste["Sur ton poste (husky)"]
        direction TB
        commit["<b>commit</b><br/>gitleaks, commitlint"]
        push["<b>push</b><br/>tests unitaires"]
        commit --> push
    end
    subgraph ci["CI, à chaque push sur main et chaque pull request"]
        direction TB
        rapide["<b>En parallèle</b><br/>gitleaks, commitlint<br/>back : build et tests unitaires<br/>front : tests, typage, build"]
        lent["<b>Si back et front sont verts</b><br/>intégration Postgres et Sonar<br/>EcoIndex"]
        rapide --> lent
    end
    subgraph acote["À côté"]
        direction TB
        stryker["<b>Chaque lundi</b><br/>Stryker"]
        slides["<b>Slides modifiées</b><br/>GitHub Pages"]
        release["<b>Tag v*</b><br/>notes de version"]
    end
    poste --> ci
    ci ~~~ acote
```

| Contrôle | Quand | Bloquant ? |
|---|---|---|
| Secrets (`gitleaks`) | commit, CI | oui |
| Messages de commit (`commitlint`) | commit, pull request | oui |
| Tests unitaires, back et front | push, CI | oui |
| Build et typage | CI | oui |
| Intégration avec Postgres | CI, après les tests rapides | oui |
| Sonar | avec l'intégration | non, il donne son avis dans SonarCloud |
| EcoIndex, 85 minimum sur chaque page | CI, après les tests rapides | oui |
| CodeScene | pull request, par son application GitHub | à régler dans CodeScene |
| Mutation Testing (`Stryker`) | le lundi, ou à la demande | non |

Le rapport EcoIndex s'exporte à chaque exécution : ouvre la CI dans l'onglet **Actions**, les scores et le lien de téléchargement sont dans le résumé. Il est gardé 30 jours et se lit en ouvrant `results.html`.

Sans les secrets (sur un fork, par exemple), Sonar et le dashboard Stryker sont sautés. Le reste tourne normalement.

## Sur ton poste
```bash
npm install           # à la racine, une seule fois : installe les hooks
brew install gitleaks # facultatif : sinon seule la CI cherche les secrets
```

Les messages de commit suivent les [Conventional Commits](https://www.conventionalcommits.org/fr) : `feat: un chasseur rejoint la partie`. Le changelog en est déduit.

Pour pousser un test volontairement rouge : `git push --no-verify`.

## Mise en place, pour l'administrateur du dépôt

### 1. GitHub Pages
**Settings > Pages > Source : GitHub Actions**. Puis **Actions > Slides > Run workflow**.
Les slides sont publiées sur https://coda-dijon.github.io/pratiques-avancees-testing-m2/

### 2. SonarCloud
1. Sur [sonarcloud.io](https://sonarcloud.io/projects/create), créer un projet **à la main** dans l'organisation `coda-school`, avec la clé `coda-school_pratiques-avancees-testing-m2`, en **public**.
2. Choisir la définition du nouveau code : `Previous version` convient.
3. Vérifier que la branche principale s'appelle `main` (**Administration > Branches**).
4. Créer un jeton dans **My Account > Security**.
5. L'ajouter au dépôt sous le nom `SONAR_TOKEN`.

Le dépôt est dans `Coda-Dijon`, le projet Sonar dans `coda-school` : l'analyse marche, mais Sonar ne pourra sans doute pas commenter les pull requests.

### 3. Dashboard Stryker
1. Se connecter avec GitHub sur [dashboard.stryker-mutator.io](https://dashboard.stryker-mutator.io) et activer le dépôt `Coda-Dijon/pratiques-avancees-testing-m2`.
2. Copier la clé affichée, elle ne l'est qu'une fois.
3. L'ajouter au dépôt sous le nom `STRYKER_DASHBOARD_API_KEY`.
4. Lancer **Actions > Mutation Testing > Run workflow** : le badge apparaît après cette première analyse.

### 4. CodeScene
Rien à ajouter dans les workflows : CodeScene analyse le dépôt lui-même.
1. Sur [codescene.io](https://codescene.io), créer un projet à partir du dépôt.
2. Dans la configuration du projet, exclure `slides/` et `example-mapping/`.
3. Activer l'intégration aux pull requests, qui installe l'application GitHub.
4. Relever le numéro du projet dans son adresse (`codescene.io/projects/<numéro>`), rendre ses badges publics, puis décommenter la ligne CodeScene en haut du `README.md`.

### 5. Ajouter un secret
**Settings > Secrets and variables > Actions > New repository secret**, ou dans un terminal, qui demande la valeur sans l'afficher :

```bash
gh secret set SONAR_TOKEN --repo Coda-Dijon/pratiques-avancees-testing-m2
gh secret set STRYKER_DASHBOARD_API_KEY --repo Coda-Dijon/pratiques-avancees-testing-m2
```

### 6. Protéger `main` (conseillé)
**Settings > Rules > Rulesets** : exiger une pull request, et ces contrôles au vert : `Secrets (gitleaks)`, `Messages de commit`, `Back, build et tests unitaires`, `Front, tests et build`, `Intégration (Postgres) et Sonar`, `EcoIndex`.

## Publier une version
```bash
npm run changelog -- --tag v1.0.0
git add CHANGELOG.md && git commit -m "docs(changelog): v1.0.0"
git tag v1.0.0
git push origin main v1.0.0
```

Le tag crée la version sur GitHub, avec ses notes.
