# Pratiques avancées de testing
[![CI](https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/actions/workflows/ci.yml)
[![Slides](https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/actions/workflows/slides.yml/badge.svg?branch=main)](https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/actions/workflows/slides.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=coda-school_pratiques-avancees-testing-m2&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=coda-school_pratiques-avancees-testing-m2)
[![Reliability](https://sonarcloud.io/api/project_badges/measure?project=coda-school_pratiques-avancees-testing-m2&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=coda-school_pratiques-avancees-testing-m2)
[![Maintainability](https://sonarcloud.io/api/project_badges/measure?project=coda-school_pratiques-avancees-testing-m2&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=coda-school_pratiques-avancees-testing-m2)
[![Couverture](https://sonarcloud.io/api/project_badges/measure?project=coda-school_pratiques-avancees-testing-m2&metric=coverage)](https://sonarcloud.io/summary/new_code?id=coda-school_pratiques-avancees-testing-m2)
[![Mutation Testing](https://img.shields.io/endpoint?style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2FCoda-Dijon%2Fpratiques-avancees-testing-m2%2Fmain)](https://dashboard.stryker-mutator.io/reports/github.com/Coda-Dijon/pratiques-avancees-testing-m2/main)
[![CodeScene Average Code Health](https://codescene.io/projects/89829/status-badges/average-code-health)](https://codescene.io/projects/89829)
[![CodeScene Hotspot Code Health](https://codescene.io/projects/89829/status-badges/hotspot-code-health)](https://codescene.io/projects/89829)
[![EcoIndex](https://img.shields.io/badge/EcoIndex-%E2%89%A5%2085-2f9e44)](https://github.com/Coda-Dijon/pratiques-avancees-testing-m2/actions/workflows/ci.yml)
[![Licence](https://img.shields.io/github/license/Coda-Dijon/pratiques-avancees-testing-m2)](LICENSE)

[![Pratiques avancées de testing : le bon chasseur, le mauvais chasseur, et le bon test](img/cover.webp)](https://coda-dijon.github.io/pratiques-avancees-testing-m2/)
> "Le mauvais test, il assert un truc, il passe au vert. Le bon test, il assert un truc, il passe au vert… mais c'est un bon test."

Module de M2 Architecture / Développement logiciel, sur 5 jours, avec un seul fil rouge : le système de gestion des parties de chasse du Bouchonnois.

## Le contexte
Nos vaillants chasseurs du Bouchonnois ont besoin de pouvoir gérer leurs parties de chasse.
Ils ont fait développer un système par l'entreprise `Toshiba`... et depuis, plus rien n'avance.

Pourtant, sur le papier, tout va bien : les tests passent et le coverage affiche de bons chiffres. Sauf que personne n'ose plus toucher au code sans croiser les doigts.

Ce qui est attendu du système a été clarifié pendant un atelier d'[Example Mapping](https://xtrem-tdd.netlify.app/Flavours/Practices/example-mapping) :

![Example Mapping du Bouchonnois](example-mapping/example-mapping.webp)

## Pré-requis
- [.NET 10](https://dotnet.microsoft.com/download)
- [Node.js 24](https://nodejs.org/)
- [Docker](https://www.docker.com/), démarré
- Avant le premier jour, télécharger les images (plusieurs centaines de Mo) :

```bash
cd src
docker compose pull postgres
docker compose build
```

## Lancer le système
```bash
cd src
docker compose up --build
```

| Quoi | Où |
|---|---|
| Application | http://localhost:3000 |
| API | http://localhost:8080/parties |
| Documentation de l'API ([Scalar](https://scalar.com/)) | http://localhost:8080/scalar |
| Description OpenAPI | http://localhost:8080/openapi/v1.json |
| Alerte aux habitants | http://localhost:8081/alertes, documentée sur http://localhost:8081/scalar |
| Postgres | `localhost:5432`, base `bouchonnois`, utilisateur `bouchonnois`, mot de passe `galinette` |

Démarrer une partie sans passer par le front :

```bash
curl -i http://localhost:8080/parties -H 'Content-Type: application/json' -d '{
  "terrain": { "nom": "Pitibon sur Sauldre", "nbGalinettes": 4 },
  "chasseurs": [{ "nom": "Dédé", "nbBalles": 20 }, { "nom": "Bernard", "nbBalles": 8 }]
}'
```

Pour repartir d'une base vide, depuis `src` : `docker compose down --volumes` (efface toutes les parties de chasse).

## L'architecture
Du plus large au plus précis, avec les trois premiers niveaux du [modèle C4](https://c4model.com/).

### Niveau 1 : le contexte
Qui utilise le système, et pour quoi faire ?

```mermaid
flowchart LR
    chasseur(["<b>Chasseur</b><br/>participe à une partie de chasse"]):::personne
    habitant(["<b>Habitant</b><br/>veut sortir de chez lui sans danger"]):::personne
    bouchonnois["<b>Système du Bouchonnois</b><br/>gère les parties de chasse<br/>et garde la trace de chaque événement"]:::systeme

    chasseur -->|"démarre une partie, tire,<br/>prend l'apéro, suit le journal"| bouchonnois
    habitant -->|"demande s'il peut sortir"| bouchonnois

    classDef personne fill:#f2c14e,stroke:#1b3b32,color:#10241f
    classDef systeme fill:#1b3b32,stroke:#10241f,color:#faf7f0
    classDef conteneur fill:#2f6354,stroke:#10241f,color:#ffffff
    classDef composant fill:#d5e8d4,stroke:#1b3b32,color:#10241f
    classDef externe fill:#e4e0d5,stroke:#5c4033,color:#10241f
```

### Niveau 2 : les conteneurs
Ce qui tourne quand on lance `docker compose up`.

```mermaid
flowchart TB
    chasseur(["<b>Chasseur</b>"]):::personne
    habitant(["<b>Habitant</b>"]):::personne

    subgraph systeme["Système du Bouchonnois"]
        front["<b>Front</b> :3000<br/>React, TypeScript"]:::conteneur
        alerte["<b>Alerte.Api</b> :8081<br/>ASP.NET Core<br/>peut-on sortir sans danger ?"]:::conteneur
        api["<b>Bouchonnois.Api</b> :8080<br/>ASP.NET Core, SignalR<br/>les parties de chasse"]:::conteneur
        postgres[("<b>Postgres</b> :5432<br/>parties, chasseurs, events")]:::conteneur
    end

    chasseur -->|navigateur| front
    habitant -->|HTTP| alerte
    front -->|"HTTP + SignalR"| api
    alerte -->|"HTTP : GET /parties"| api
    api -->|SQL| postgres

    classDef personne fill:#f2c14e,stroke:#1b3b32,color:#10241f
    classDef systeme fill:#1b3b32,stroke:#10241f,color:#faf7f0
    classDef conteneur fill:#2f6354,stroke:#10241f,color:#ffffff
    classDef composant fill:#d5e8d4,stroke:#1b3b32,color:#10241f
    classDef externe fill:#e4e0d5,stroke:#5c4033,color:#10241f
```

### Niveau 3 : les composants de `Bouchonnois.Api`
Les flèches vont de l'appelant vers l'appelé, les pointillés de l'implémentation vers son interface.

```mermaid
flowchart TB
    front["<b>Front</b>"]:::externe
    alerte["<b>Alerte.Api</b>"]:::externe
    postgres[("<b>Postgres</b>")]:::externe

    subgraph api["Bouchonnois.Api"]
        endpoints["<b>PartiesEndpoints</b><br/>les routes HTTP"]:::composant
        diffusion["<b>RepositoryAvecDiffusionDuJournal</b><br/>diffuse le journal après chaque sauvegarde"]:::composant
        hub["<b>JournalHub</b><br/>SignalR"]:::composant
    end

    subgraph metier["Bouchonnois"]
        service["<b>PartieDeChasseService</b><br/>les cas d'utilisation"]:::composant
        domaine["<b>PartieDeChasse</b><br/>Chasseur, Terrain, Event"]:::composant
        port{{"<b>IPartieDeChasseRepository</b>"}}:::composant
    end

    subgraph infra["Bouchonnois.Infrastructure"]
        lecture["<b>PostgresPartieDeChasseQueryRepository</b><br/>la liste des parties"]:::composant
        repository["<b>PostgresPartieDeChasseRepository</b><br/>Dapper, Mapster"]:::composant
    end

    front --> endpoints
    alerte --> endpoints
    endpoints --> service
    endpoints -->|"via IPartieDeChasseQueryRepository"| lecture
    endpoints -->|"détail et journal"| port
    service --> domaine
    service --> port
    diffusion -.-> port
    repository -.-> port
    diffusion --> repository
    diffusion --> hub
    hub -->|"journal en direct"| front
    lecture --> postgres
    repository --> postgres

    classDef personne fill:#f2c14e,stroke:#1b3b32,color:#10241f
    classDef systeme fill:#1b3b32,stroke:#10241f,color:#faf7f0
    classDef conteneur fill:#2f6354,stroke:#10241f,color:#ffffff
    classDef composant fill:#d5e8d4,stroke:#1b3b32,color:#10241f
    classDef externe fill:#e4e0d5,stroke:#5c4033,color:#10241f
```

## Les histoires
Chaque histoire part d'un symptôme, propose un concept, puis une mission.

- **`main`** : le code de départ, les énoncés et les slides. C'est là que tu commences
- **`solution`** : l'évolution du code, une histoire après l'autre, avec un tag à la fin de chacune

| Pour | Commande |
|---|---|
| Commencer le module | `git switch -c mon-travail main` |
| Prendre le module en route, à l'histoire 3 | `git switch -c histoire-3 histoire-2-fin` |
| Regarder le corrigé de l'histoire 1 | `git switch --detach histoire-1-fin` |
| Voir tout ce que change l'histoire 1 | `git diff main histoire-1-fin -- src` |
| Suivre une histoire pas à pas | `git log --reverse --oneline histoire-2-fin..histoire-3-fin` |

1. [Le bon test ne ment pas](histoires/01.le-bon-test-ne-ment-pas/enonce.md) : Mutation Testing, et le test qui n'attend pas
2. [Le bon test, on le lit](histoires/02.le-bon-test-on-le-lit/enonce.md) : Test Data Builders et assertions métier
3. [Le bon test, parfois, ne s'écrit pas à la main](histoires/03.le-bon-test-ne-secrit-pas-a-la-main/enonce.md) : Approval Testing, refactoring et nouvelle fonctionnalité
4. [Le bon test couvre ce que tu n'as pas pensé à tester](histoires/04.le-bon-test-couvre-ce-que-tu-nas-pas-pense-a-tester/enonce.md) : Property-Based Testing, jusqu'à Postgres
5. [Le bon test protège l'architecture](histoires/05.le-bon-test-protege-larchitecture/enonce.md) : fitness functions
6. [Le bon test va jusqu'au bout](histoires/06.le-bon-test-va-jusquau-bout/enonce.md) : tests de bout en bout, avec Playwright
7. [Le bon test tient parole](histoires/07.le-bon-test-tient-parole/enonce.md) : contrats entre services, avec Pact
8. [Le bon test n'oublie personne](histoires/08.le-bon-test-noublie-personne/enonce.md) : accessibilité, avec Playwright et axe
9. [Le test généré par IA ne se croit pas sur parole](histoires/09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/enonce.md) : juger une suite générée, puis améliorer le prompt

Pour finir, à toi de jouer sur un de tes projets : [l'évaluation et son barème](evaluation/enonce.md)

Et pour la suite, dans ta propre base de tests : [ta checklist pour lundi](docs/checklist-pour-lundi.md)

## Les slides
Un deck, une section par histoire, dans [`slides/`](slides/README.md) : `cd slides && npm install && npm run slides`

En ligne : https://coda-dijon.github.io/pratiques-avancees-testing-m2/

## Le code
| Projet | Rôle |
|---|---|
| `src/back/Bouchonnois` | le métier et ses cas d'utilisation |
| `src/back/Bouchonnois.Infrastructure` | la persistance Postgres : `Dapper` pour les requêtes, `Mapster` pour passer des tables au domaine |
| `src/back/Bouchonnois.Api` | l'API ASP.NET Core, qui diffuse aussi le journal en direct avec `SignalR` |
| `src/back/Alerte.Api` | un service pour les habitants : peut-on sortir de chez soi sans danger ? Il interroge l'API du Bouchonnois |
| `src/front` | l'application en React, TypeScript et Vite |
| `src/back/Bouchonnois.Tests` | les tests unitaires du métier |
| `src/back/Bouchonnois.ArchitectureTests` | les règles d'architecture et les conventions de l'équipe |
| `src/back/Alerte.Tests` | les tests unitaires du service d'alerte |
| `src/back/Bouchonnois.IntegrationTests` | les tests de l'API et de la persistance, avec un vrai Postgres ([Testcontainers](https://dotnet.testcontainers.org/)) |
| `src/e2e` | `Playwright` et les `Page Objects` du front : le premier test de bout en bout s'écrit à l'histoire 6 |

## Développer le front
Avec l'API démarrée :

```bash
cd src/front
npm install
npm run dev   # http://localhost:3000
```

Le conteneur `front` occupe le même port : arrête-le avant, depuis `src`, avec `docker compose stop front`.

## Lancer les tests
```bash
cd src/back
dotnet test Bouchonnois.Tests   # unitaires, sans Docker
dotnet test Bouchonnois.slnx    # tous, Docker démarré
```

Et pour le front :

```bash
cd src/front
npm test
```

## Lancer Stryker
L'outil s'installe une seule fois : `dotnet tool install -g dotnet-stryker`

```bash
cd src/back/Bouchonnois.Tests
dotnet stryker --open-report
```

⚠️ Toujours depuis `src/back/Bouchonnois.Tests`. Lancé depuis `src/back`, `Stryker` trouve la solution et ajoute les tests d'intégration : un Postgres démarre pour chaque mutant, et l'analyse passe d'environ une minute à beaucoup plus.

## L'intégration continue
Ce qui tourne, quand, et comment l'installer : [`docs/ci.md`](docs/ci.md). Une fois le dépôt cloné, `npm install` à la racine active les hooks Git.

## Origine
Repris du [Refactoring du Bouchonnois](https://github.com/ythirion/refactoring-du-bouchonnois) et de l'atelier [Le bon chasseur, le mauvais chasseur, et le bon test](https://github.com/ythirion/le-bon-chasseur-le-mauvais-chasseur-et-le-bon-test).
