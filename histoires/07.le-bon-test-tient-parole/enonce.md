# Histoire 7 : Le bon test tient parole
> "Integrated tests are a scam." — J.B. Rainsberger

> Point de départ : ton code de l'histoire précédente, ou le tag `histoire-6-fin`.

## Rouge, mais muet
À la fin de l'histoire 6, un test de bout en bout surveille les flèches :

```mermaid
flowchart LR
    front["<b>Front</b><br/>src/front"] -->|"HTTP"| api["<b>Bouchonnois.Api</b>"]
    alerte["<b>Alerte.Api</b><br/>peut-on sortir sans danger ?"] -->|"GET /parties"| api
```

Quand l'API renomme `Status` en `Statut`, il devient rouge. Mais il faut démarrer tout le système, et il répond seulement : `element(s) not found`. Il ne dit ni quel service est en faute, ni que l'alerte envoie les habitants en forêt.

On voudrait un test qui dise : *"ce changement casse l'alerte et le front, il leur manque `status`"*. Et qui le dise **avant** de livrer, sans rien démarrer d'autre que l'API.

## Le concept : les contrats pilotés par les consommateurs
Jusqu'ici, chaque équipe teste contre l'idée qu'elle se fait de l'autre : `api.test.ts` remplace `fetch` par un `fake`, `BulletinTests.cs` fabrique lui-même ses parties.

Le `Consumer-Driven Contract Testing` (`CDCT`) coupe le problème en deux :

1. **Le consommateur** écrit un test contre une `fake` API : *"quand je demande ça, j'ai besoin de ça"*. S'il passe, le test produit un fichier : le **contrat**.
2. **Le fournisseur** rejoue les requêtes de ce fichier sur sa vraie API, et compare ses réponses aux attentes.

Les deux moitiés ne tournent jamais ensemble, mais elles sont reliées par le même fichier. Personne ne teste plus contre l'idée qu'il se fait de l'autre.

> Prends le temps de lire [Consumer-Driven Contracts](https://martinfowler.com/articles/consumerDrivenContracts.html), et la documentation de [Pact](https://docs.pact.io/), l'outil qu'on va utiliser.

### Demander seulement ce dont on a besoin
Un contrat n'est pas la description de l'API : c'est la liste de ce dont **un** consommateur se sert. Tout champ en trop empêchera l'API d'évoluer, pour rien.

### Valeur exacte, ou même type ?
Pour chaque champ, le consommateur choisit ce qu'il exige :

| Besoin | Règle |
|---|---|
| « un texte, n'importe lequel » | même type |
| « une date dans ce format » | expression régulière |
| « exactement cette valeur, mon code la compare » | égalité |

⚠️ Dans `Pact`, une règle « même type » posée sur un tableau ou un objet **s'applique aussi à tout ce qu'il contient**.

### Les situations de départ
*"Quand il y a une partie en cours, je veux..."* : le consommateur nomme une situation (`provider state`), le fournisseur sait la mettre en place avant de rejouer la requête.

## Ta mission (partie 1) : le contrat de l'alerte
1. Ajoute `PactNet` à `Alerte.Tests`.
2. De quels champs de `GET /parties` l'alerte se sert-elle **vraiment** ? Relis `Bulletin.cs`.
3. Écris le test du contrat, avec le vrai `ClientDuBouchonnois` branché sur la `fake` API de `Pact`. Range le fichier produit dans `src/contrats` (`PactDir`).
4. Quelles situations changent le bulletin ? Une interaction pour chacune.
5. Ouvre le fichier généré. Une autre équipe comprendrait-elle ce que tu attends ? Commite-le.

## Ta mission (partie 2) : l'API tient-elle parole ?
1. Ajoute `PactNet` et `PactNet.Output.Xunit` à `Bouchonnois.IntegrationTests`.
2. `Pact` n'est pas écrit en .NET : il appelle l'API par une vraie adresse, pas par le serveur en mémoire. La plomberie est offerte :

```csharp
public class BouchonnoisSurUnVraiPort : BouchonnoisFixture, IAsyncLifetime
{
    public Uri Adresse { get; private set; } = null!;

    public BouchonnoisSurUnVraiPort() => UseKestrel(0);

    public new async Task InitializeAsync()
    {
        await base.InitializeAsync();
        StartServer();
        Adresse = new Uri(Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First());
    }
}
```

3. Écris le test qui vérifie les contrats de `src/contrats` avec `PactVerifier`.
4. Mets en place les situations de départ : `Pact` envoie leur nom en `POST` à l'adresse donnée par `WithProviderStateUrl`. Cette adresse ne doit exister **que** dans les tests (`ConfigureTestServices` et un `IStartupFilter`). Chaque situation part d'une base vide.
5. C'est vert ? Prouve que ça peut échouer. Essaie **les deux** changements, l'un après l'autre :
   - renomme `Status` en `Statut`, comme dans l'histoire 6
   - garde le nom, mais change la valeur : `lower(p.status) AS Status` dans la requête SQL
6. L'un des deux passe inaperçu ? Ton contrat ment : corrige-le.

## Ta mission (partie 3) : le contrat du front
1. Ajoute `@pact-foundation/pact` à `src/front`, et écris le contrat dans `src/contrat.test.ts`, avec les vraies fonctions de `api.ts`. Le front appelle `/api/...` et `nginx` retire ce préfixe : à toi de faire pareil dans le test.
2. Couvre au moins : la liste des parties, démarrer une partie, consulter une partie, un tir refusé pendant l'apéro.
3. Le message du refus s'affiche tel quel à l'écran. Son texte doit-il faire partie du contrat ?
4. Consulter une partie demande de connaître son identifiant : une situation de départ accepte des paramètres.
5. Fais vérifier les deux contrats par l'API, puis réponds **à l'aide des contrats** :
   - Qui casse-t-on en retirant `nbGalinettes` de la liste des parties ?
   - Qui casse-t-on en supprimant `GET /parties/{id}/status` ?

## Ta mission (partie 4) : peut-on livrer ?
Un contrat vérifié hier ne dit pas quelle version tourne en production. Le `Pact Broker` garde la trace de qui attend quoi, et de qui l'a vérifié.

Ajoute ces deux services à `src/docker-compose.yml`. Le profil `contrats` évite de les démarrer avec le reste :

```yaml
  pact-broker:
    image: pactfoundation/pact-broker:3
    profiles: [ contrats ]
    environment:
      PACT_BROKER_DATABASE_URL: sqlite:////tmp/pact-broker.sqlite3
    ports:
      - "9292:9292"
    healthcheck:
      test: [ "CMD-SHELL", "wget -q -O - http://127.0.0.1:9292/diagnostic/status/heartbeat" ]
      interval: 2s
      timeout: 3s
      retries: 20

  pact:
    image: pactfoundation/pact-cli:1
    profiles: [ contrats ]
    environment:
      PACT_BROKER_BASE_URL: http://pact-broker:9292
    volumes:
      - ./contrats:/contrats
    depends_on:
      pact-broker:
        condition: service_healthy
```

1. Publie les contrats de tes consommateurs, puis regarde http://localhost:9292 :

```bash
docker compose run --rm pact publish /contrats --consumer-app-version=1.0 --branch=main
```

2. Dans ton test de vérification, quand la variable `PACT_BROKER_URL` est présente, lis les contrats depuis le broker (`WithPactBrokerSource`) et publie le résultat (`PublishResults`) avec la version donnée par `VERSION`.
3. Vérifie la version `1.0` de l'API, puis déclare que tout est en production :

```bash
PACT_BROKER_URL=http://localhost:9292 VERSION=1.0 dotnet test back/Bouchonnois.IntegrationTests --filter ContratsTests

docker compose run --rm pact broker record-deployment --pacticipant=Bouchonnois --version=1.0 --environment=production
# puis la même commande pour Alerte et pour Front
```

4. Renomme `Status` en `Statut`, vérifie cette version `2.0`, puis pose la question :

```bash
docker compose run --rm pact broker can-i-deploy --pacticipant=Bouchonnois --version=2.0 --to-environment=production
```

5. L'équipe tient à son `Statut`. En combien de livraisons, et dans quel ordre, peut-on y arriver sans jamais casser personne ?

Pour tout arrêter : `docker compose --profile contrats down`.

## Pour aller plus loin
- Le front reçoit aussi le journal en direct, par `SignalR`. Ce n'est pas une requête HTTP : `Pact` sait décrire des [messages](https://docs.pact.io/getting_started/how_pact_works#non-http-testing-message-pact). Qu'est-ce que ça changerait ?
- Quelqu'un modifie le test du contrat mais oublie de commiter le fichier généré. Comment la CI pourrait-elle le voir ?

## Reflect
- L'API publie déjà une description OpenAPI. Que dit-elle que les contrats ne disent pas ? Et l'inverse ?
- Un contrat vert prouve-t-il que l'alerte donne le bon conseil ? Que reste-t-il à tester, et avec quelle technique ?
- Ici, une seule équipe possède les trois services, dans un seul dépôt. Les contrats valent-ils leur coût ? À partir de quand ?
- Et si l'API appartenait à une autre entreprise, avec des milliers de consommateurs inconnus ?

## Solution
Une fois l'histoire terminée : le code et le guide étape par étape (`solution.md`, à côté de cet énoncé) sont au tag `histoire-7-fin`.
