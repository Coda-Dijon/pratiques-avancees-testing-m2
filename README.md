# Pratiques avancées de testing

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
- [Docker](https://www.docker.com/), démarré
- Avant le premier jour, télécharger les images (plusieurs centaines de Mo) :

```bash
docker compose pull postgres
docker compose build
```

## Lancer le système
```bash
docker compose up --build
```

| Quoi | Où |
|---|---|
| API | http://localhost:8080/parties |
| Description OpenAPI | http://localhost:8080/openapi/v1.json |
| Postgres | `localhost:5432`, base `bouchonnois`, utilisateur `bouchonnois`, mot de passe `galinette` |

Démarrer une partie :

```bash
curl -i http://localhost:8080/parties -H 'Content-Type: application/json' -d '{
  "terrain": { "nom": "Pitibon sur Sauldre", "nbGalinettes": 4 },
  "chasseurs": [{ "nom": "Dédé", "nbBalles": 20 }, { "nom": "Bernard", "nbBalles": 8 }]
}'
```

Pour repartir d'une base vide : `docker compose down --volumes` (efface toutes les parties de chasse).

## Le code
| Projet | Rôle |
|---|---|
| `src/Bouchonnois` | le métier et ses cas d'utilisation |
| `src/Bouchonnois.Infrastructure` | la persistance Postgres |
| `src/Bouchonnois.Api` | l'API ASP.NET Core |
| `src/Bouchonnois.Tests` | les tests unitaires |
| `src/Bouchonnois.IntegrationTests` | les tests de l'API et de la persistance, avec un vrai Postgres ([Testcontainers](https://dotnet.testcontainers.org/)) |

## Lancer les tests
```bash
cd src
dotnet test Bouchonnois.Tests   # unitaires, sans Docker
dotnet test Bouchonnois.slnx    # tous, Docker démarré
```

## Origine
Repris du [Refactoring du Bouchonnois](https://github.com/ythirion/refactoring-du-bouchonnois) et de l'atelier [Le bon chasseur, le mauvais chasseur, et le bon test](https://github.com/ythirion/le-bon-chasseur-le-mauvais-chasseur-et-le-bon-test).
