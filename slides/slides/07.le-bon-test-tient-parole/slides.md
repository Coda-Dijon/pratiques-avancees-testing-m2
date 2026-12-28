---
routeAlias: histoire-7
layout: image
image: /07.le-bon-test-tient-parole/cover.webp
---

---
codeSlide: true
---

# Rouge, mais muet

Notre test de bout en bout a vu le renommage de `Status` :

```text
Locator: locator('.carte-partie').filter({ hasText: 'Pitibon sur Sauldre' }).locator('.badge')
Expected: "En cours"
Error: element(s) not found
```

<div class="mt-6" v-click>

Ce qu'on aurait voulu lire, **avant** de livrer :

```text
Ce changement de l'API casse l'alerte et le front : il leur manque « status »
```

</div>

<div class="accent-badge mt-8" v-click>Quel test pourrait dire ça ?</div>

---
codeSlide: true
---

# Je développe l'alerte

<div class="grid grid-cols-3 gap-4 mt-3">

<Etape :numero="1" titre="J'ai besoin de l'API">
  <Serveur :x="2" :y="4" nom="Alerte" detail="mon code" />
  <Serveur :x="172" :y="4" nom="API" detail="une autre équipe" couleur="#2f5c4f" />
  <Fleche :x1="106" :y1="66" :x2="162" :y2="66" />
  <template #legende>Mon service lit <code>GET /parties</code>, puis dit aux habitants s'ils peuvent sortir.</template>
</Etape>

<Etape v-click :numero="2" titre="Pas dans mes tests">
  <Serveur :x="2" :y="4" nom="Alerte" detail="mon code" />
  <Serveur :x="172" :y="4" nom="API" detail="et sa base" couleur="#2f5c4f" />
  <Fleche :x1="106" :y1="66" :x2="162" :y2="66" couleur="#b3261e" />
  <path d="M120 52l28 28M148 52l-28 28" stroke="#b3261e" stroke-width="5" />
  <template #legende>La démarrer avec sa base, à chaque test ? Trop lent, et je ne choisis pas ses données.</template>
</Etape>

<Etape v-click :numero="3" titre="J'écris un fake">
  <Serveur :x="2" :y="4" nom="Alerte" detail="mon code" />
  <Serveur :x="172" :y="4" nom="Fake API" detail="écrite par moi" faux />
  <Fleche :x1="162" :y1="66" :x2="106" :y2="66" couleur="#14704a" />
  <template #legende>J'invente sa réponse : une partie faite à la main, comme je crois que l'API l'envoie.</template>
</Etape>

</div>

<div v-click class="mt-4">

```csharp
var bulletin = Bulletin.Pour([new PartieDeChasse("Le Bouchonnois", "EnCours")]);

Check.That(bulletin.Niveau).IsEqualTo("Danger");
```

</div>

<div class="accent-badge mt-3" v-click>Vert ! Mais qui a dit que l'API répond comme ça ?</div>

<!--
Le code vient de `BulletinTests.cs`, raccourci. Le front fait pareil dans `api.test.ts`, en remplaçant `fetch`.
Faire dire aux étudiants : c'est ce que tout le monde fait, et c'est une bonne idée. Le problème est juste après.
-->

---
codeSlide: true
---

# Le fake n'est pas le vrai

<svg viewBox="0 0 880 310" class="w-full mt-2">
  <text x="200" y="22" style="font: 400 17px Bungee, sans-serif; text-anchor: middle" fill="#1b3b32">Dans nos tests</text>
  <text x="680" y="22" style="font: 400 17px Bungee, sans-serif; text-anchor: middle" fill="#1b3b32">En vrai</text>
  <path d="M440 0v310" stroke="#1b3b32" stroke-width="3" stroke-dasharray="8 7" />
  <Serveur :x="20" :y="50" nom="Alerte" />
  <Serveur :x="300" :y="50" nom="Fake API" detail="écrite par moi" faux />
  <Fleche :x1="130" :y1="92" :x2="285" :y2="92" texte="GET /parties" code />
  <Fleche :x1="285" :y1="128" :x2="130" :y2="128" texte="status" couleur="#14704a" dessous code />
  <Feu :x="60" :y="232" vert texte="« Danger, une partie est en cours »" />
  <Serveur :x="500" :y="50" nom="Alerte" />
  <Serveur :x="780" :y="50" nom="Vraie API" couleur="#2f5c4f" />
  <Fleche :x1="610" :y1="92" :x2="765" :y2="92" texte="GET /parties" code />
  <Fleche :x1="765" :y1="128" :x2="610" :y2="128" texte="statut" couleur="#b3261e" dessous code />
  <Feu :x="530" :y="232" texte="« Vous pouvez sortir sans danger »" />
</svg>

<div class="accent-badge mt-4">L'API a renommé un champ, et mon fake ne le sait pas</div>

---
codeSlide: true
---

# Couper la flèche en deux

<svg viewBox="0 0 880 290" class="w-full mt-2">
  <rect width="350" height="215" y="35" fill="#fff" />
  <rect width="350" height="215" x="530" y="35" fill="#fff" />
  <text x="175" y="22" style="font: 400 17px Bungee, sans-serif; text-anchor: middle" fill="#1b3b32">1. Le consommateur</text>
  <text x="705" y="22" style="font: 400 17px Bungee, sans-serif; text-anchor: middle" fill="#1b3b32">2. Le fournisseur</text>
  <Serveur :x="15" :y="65" nom="Alerte" detail="la vraie" />
  <Serveur :x="235" :y="65" nom="Fake API" detail="Pact" faux />
  <Fleche :x1="122" :y1="108" :x2="222" :y2="108" texte="requête" />
  <Fleche :x1="222" :y1="146" :x2="122" :y2="146" texte="réponse" dessous />
  <Contrat :x="395" :y="62" />
  <Fleche :x1="340" :y1="125" :x2="388" :y2="125" texte="écrit" />
  <Fleche :x1="494" :y1="125" :x2="542" :y2="125" texte="lu" />
  <Serveur :x="555" :y="65" nom="Fake client" detail="Pact" faux />
  <Serveur :x="775" :y="65" nom="API" detail="la vraie" couleur="#2f5c4f" />
  <Fleche :x1="662" :y1="108" :x2="762" :y2="108" texte="requête" />
  <Fleche :x1="762" :y1="146" :x2="662" :y2="146" texte="réponse" dessous />
</svg>

<div class="text-lg">

Les deux moitiés ne tournent **jamais** ensemble, mais elles partagent le même fichier.

</div>

<div class="flex items-center gap-6 mt-4">

<div class="accent-badge">Consumer-Driven Contract : c'est le consommateur qui l'écrit</div>

<a href="https://yoan-thirion.gitbook.io/knowledge-base/software-craftsmanship/testing/improve-the-design-and-testing-of-your-micro-services-through-consumer-driven-contract-tests" target="_blank" class="link-preview link-preview-sm">
  <div class="link-preview-title">CDC Tests</div>
  <div class="link-preview-url">yoan-thirion.gitbook.io</div>
</a>

</div>

<!--
Comparer avec le bout en bout : ici un seul vrai service à la fois, chaque équipe avance à son rythme, et l'échec dit quel champ manque, et à qui.
"Integrated tests are a scam", J.B. Rainsberger
-->

---
codeSlide: true
---

# Le contrat, côté alerte

<div class="grid grid-cols-3 gap-4 mt-3">

<Etape :numero="1" titre="Je dis mon besoin">
  <rect x="4" y="38" width="88" height="52" fill="#1b3b32" />
  <text x="48" y="70" style="font: 700 18px Quicksand, sans-serif; text-anchor: middle" fill="#faf7f0">Test</text>
  <Fleche :x1="98" :y1="64" :x2="162" :y2="64" couleur="#dd7a4c" />
  <Serveur :x="172" :y="4" nom="Fake API" detail="Pact" faux />
  <template #legende>« Si on te demande <code>GET /parties</code>, réponds une partie avec <code>terrain</code> et <code>status</code>. »</template>
</Etape>

<Etape v-click :numero="2" titre="Mon vrai code l'appelle">
  <Serveur :x="2" :y="4" nom="Alerte" detail="le vrai client" />
  <Serveur :x="172" :y="4" nom="Fake API" detail="Pact" faux />
  <Fleche :x1="106" :y1="52" :x2="162" :y2="52" />
  <Fleche :x1="162" :y1="82" :x2="106" :y2="82" />
  <template #legende><code>ClientDuBouchonnois</code> envoie la requête et lit la réponse. Le bulletin dit bien « Danger ».</template>
</Etape>

<Etape v-click :numero="3" titre="Pact écrit le contrat">
  <Serveur :x="2" :y="4" nom="Fake API" detail="Pact" faux />
  <Fleche :x1="106" :y1="66" :x2="162" :y2="66" couleur="#14704a" />
  <g transform="translate(174 0) scale(.95)"><Contrat :x="0" :y="0" /></g>
  <template #legende>Test vert : mon besoin est noté dans <code>Alerte-Bouchonnois.json</code>. Je le donne à l'équipe de l'API.</template>
</Etape>

</div>

<div class="accent-badge mt-5" v-click>C'est toujours un fake, mais l'API pourra le vérifier</div>

<!--
La différence avec le fake écrit à la main : ici, ce que j'invente laisse une trace, un fichier que l'autre équipe peut relire et vérifier.
-->

---
codeSlide: true
---

# Côté alerte, en code

```csharp {all|1-3|5-11|13-18|all}
private readonly IPactBuilderV4 _contrat = Pact
    .V4("Alerte", "Bouchonnois", new PactConfig { PactDir = "../../../../../contrats" })
    .WithHttpInteractions();

_contrat                                                          // 1. Je dis mon besoin
    .UponReceiving("la liste des parties, avec une partie en cours")
    .Given("une partie en cours")
    .WithRequest(HttpMethod.Get, "/parties")
    .WillRespond()
    .WithStatus(HttpStatusCode.OK)
    .WithJsonBody(Match.MinType(new { terrain = Match.Type("Pitibon sur Sauldre"), status = "EnCours" }, 1));

await _contrat.VerifyAsync(async bouchonnois =>                   // 2. Mon vrai code l'appelle
{
    var http = new HttpClient { BaseAddress = bouchonnois.MockServerUri };
    var parties = await new ClientDuBouchonnois(http).Parties();

    Check.That(Bulletin.Pour(parties).Niveau).IsEqualTo("Danger");
});                                                               // 3. Vert : Pact écrit le contrat
```

<!--
`Match.MinType(..., 1)` : un tableau d'au moins une partie.
Cet exemple contient exprès un piège sur `status`. Ne pas le signaler : l'atelier de la partie 2 le fait trouver.
-->

---
codeSlide: true
---

# Valeur exacte, ou même type ?

<div class="mt-4 text-lg">

| Ce que fait mon code | Ce que j'exige |
|---|---|
| Il affiche le terrain | `Match.Type("Pitibon sur Sauldre")` : un texte, n'importe lequel |
| Il lit la date de début | `Match.Regex("2024-04-25T09:00:00", @"^\d{4}-\d{2}-\d{2}T")` : ce format |
| Il attend une valeur précise | `Match.Equality(...)` : celle-là, et aucune autre |

</div>

<div class="mt-6 text-lg">

Trop strict, le contrat bloque l'API pour rien. Trop souple, il laisse passer ce qui te casse.

</div>

<div class="accent-badge mt-6">« Même type », posé sur un tableau, vaut pour tout ce qu'il contient</div>

---
layout: atelier
enonce: histoires/07, partie 1
lien: 07.le-bon-test-tient-parole/enonce.md#ta-mission-partie-1--le-contrat-de-lalerte
---

# Le contrat de l'alerte

1. Écris le test de l'exemple, avec le vrai `ClientDuBouchonnois`
2. L'API renvoie sept champs : pourquoi n'en demander que deux ?
3. Quelles autres **situations** changent le bulletin ? Une interaction pour chacune
4. Ouvre le fichier produit dans `src/contrats`

<div class="accent-badge mt-6">Une autre équipe comprendrait-elle ce que tu attends ?</div>

<!--
Durée indicative : 40 min

Relance si une équipe recopie toute la réponse : « et si l'API retire nbChasseurs, est-ce que ça te dérange ? »
-->

---
layout: correction
enonce: histoires/07, partie 1
---

# Deux champs, trois situations

```csharp {all}
[Theory]
[InlineData("une partie en cours", "EnCours", "Danger")]
[InlineData("une partie à l'apéro", "Apéro", "Prudence")]
[InlineData("une partie terminée", "Terminée", "Tranquille")]
public async Task LeStatutDUnePartieDécideDuBulletin(string situation, string status, string niveau)
{
    _contrat
        .UponReceiving($"la liste des parties, avec {situation}")
        .Given(situation)
        .WithRequest(HttpMethod.Get, "/parties")
        .WillRespond()
        .WithStatus(HttpStatusCode.OK)
        .WithJsonBody(Match.MinType(new { terrain = Match.Type("Pitibon sur Sauldre"), status }, 1));
```

L'API renvoie sept champs. L'alerte en utilise deux : `terrain` et `status`.

<div class="accent-badge mt-4">Ce contrat contient un piège : on le trouve à la partie suivante</div>

---
codeSlide: true
---

# Le contrat, côté API

<div class="grid grid-cols-3 gap-4 mt-3">

<Etape :numero="1" titre="Mets-toi en situation">
  <Serveur :x="2" :y="4" nom="Fake client" detail="Pact" faux />
  <Fleche :x1="106" :y1="66" :x2="162" :y2="66" couleur="#dd7a4c" />
  <Serveur :x="172" :y="4" nom="API" detail="la vraie" couleur="#2f5c4f" />
  <template #legende>Pact lit le contrat : « Je veux <b>une partie en cours</b>. » Le test en crée une dans Postgres.</template>
</Etape>

<Etape v-click :numero="2" titre="Pact rejoue la requête">
  <Serveur :x="2" :y="4" nom="Fake client" detail="Pact" faux />
  <Serveur :x="172" :y="4" nom="API" detail="la vraie" couleur="#2f5c4f" />
  <Fleche :x1="106" :y1="52" :x2="162" :y2="52" />
  <Fleche :x1="162" :y1="82" :x2="106" :y2="82" />
  <template #legende><code>GET /parties</code>, comme l'aurait fait l'alerte. La vraie API répond, avec ses sept champs.</template>
</Etape>

<Etape v-click :numero="3" titre="Pact compare">
  <g style="font: 600 16px Fira Code, monospace" fill="#1b3b32">
    <rect x="2" y="8" width="150" height="34" fill="#d5e6df" /><text x="12" y="31">✓ terrain</text>
    <rect x="2" y="48" width="150" height="34" fill="#d5e6df" /><text x="12" y="71">✓ status</text>
  </g>
  <rect x="3" y="89" width="148" height="34" fill="none" stroke="#9aa8a3" stroke-width="2" stroke-dasharray="5 4" />
  <text x="12" y="111" style="font: 500 14px Quicksand, sans-serif" fill="#43524d">5 autres, ignorés</text>
  <Feu :x="172" :y="32" vert />
  <template #legende>Il manque <code>status</code> ? Rouge, avec le nom du champ et celui de l'alerte.</template>
</Etape>

</div>

<div class="accent-badge mt-5" v-click>L'alerte n'a jamais été démarrée</div>

---
codeSlide: true
---

# Côté API, en code

```csharp {all|2|3|4|5}
new PactVerifier("Bouchonnois")
    .WithHttpEndpoint(adresse)
    .WithDirectorySource(new DirectoryInfo("../../../../../contrats"))
    .WithProviderStateUrl(new Uri(adresse, "/situations"))
    .Verify();
```

<div class="mt-6 text-lg space-y-2">

- **La vraie API**, avec sa vraie base : c'est elle qu'on teste
- **Tous les contrats** du dossier : celui de l'alerte, et bientôt celui du front
- **Les situations** : avant chaque requête, Pact y envoie « une partie en cours »

</div>

<div class="accent-badge mt-6">L'adresse /situations n'existe que dans les tests</div>

---
layout: atelier
enonce: histoires/07, partie 2
lien: 07.le-bon-test-tient-parole/enonce.md#ta-mission-partie-2--lapi-tient-elle-parole-
---

# L'API tient-elle parole ?

1. Écris la vérification, et les situations de départ
2. C'est vert ? Casse l'API de **deux** façons, l'une après l'autre :
   - le nom : `p.status AS Statut`
   - la valeur : `lower(p.status) AS Status`
3. L'un des deux passe inaperçu ? Corrige le contrat

<div class="accent-badge mt-6">Un contrat aussi peut mentir</div>

<!--
Durée indicative : 50 min

La classe `BouchonnoisSurUnVraiPort` est donnée dans l'énoncé : ne pas y passer du temps.
Docker doit tourner.
-->

---
layout: correction
enonce: histoires/07, partie 2
---

# Le nom était vérifié, pas la valeur

`encours` au lieu de `EnCours` : le contrat reste vert, et l'habitant sort. `MinType` demande « un texte », n'importe lequel.

```diff
  terrain = Match.Type("Pitibon sur Sauldre"),
- status
+ status = Match.Equality(status)
```

L'échec dit maintenant qui, quand, et quoi :

```text
Verifying a pact between Alerte and Bouchonnois
Given une partie en cours - la liste des parties, avec une partie en cours
    has a matching body
      $[0].status -> Expected 'encours' (String) to be equal to 'EnCours' (String)
```

<div class="accent-badge mt-4">Le code compare la valeur ? Le contrat aussi</div>

---
layout: correction
enonce: histoires/07, partie 2
---

# Mettre l'API en situation

```csharp
app.Map("/situations", situations => situations.Run(async context =>
    await Préparer((await context.Request.ReadFromJsonAsync<Situation>())!)));
```

```csharp
await using (var vider = dataSource.CreateCommand("TRUNCATE parties CASCADE"))
{
    await vider.ExecuteNonQueryAsync();
}

PartieStatus? status = situation.State switch
{
    "une partie en cours" => PartieStatus.EnCours,
    "une partie à l'apéro" => PartieStatus.Apéro,
    "une partie terminée" => PartieStatus.Terminée,
    "" => null,
    _ => throw new ArgumentException($"Situation inconnue : {situation.State}")
};
```

Une situation inconnue **échoue** : sinon, un contrat serait vérifié sur une base vide sans que personne le sache.

---
layout: atelier
enonce: histoires/07, partie 3
lien: 07.le-bon-test-tient-parole/enonce.md#ta-mission-partie-3--le-contrat-du-front
---

# Le contrat du front

1. Couvre la liste, le démarrage, le détail, et un tir refusé
2. Le texte du refus fait-il partie du contrat ?
3. Fais vérifier les **deux** contrats, puis réponds sans ouvrir le code du front :
   - qui casse-t-on en retirant `nbGalinettes` de la liste ?
   - qui casse-t-on en supprimant `GET /parties/{id}/status` ?

<div class="accent-badge mt-4">Les contrats savent qui se sert de quoi</div>

<!--
Durée indicative : 40 min

Si le temps manque : seulement la liste et le tir refusé.
-->

---
layout: correction
enonce: histoires/07, partie 3
---

# Le texte du refus est libre

```ts
contrat
  .addInteraction()
  .given("une partie à l'apéro", { id: ID })
  .uponReceiving("un tir pendant l'apéro")
  .withRequest('POST', `/parties/${ID}/tirer`, (requete) => requete.jsonBody({ chasseur: 'Dédé' }))
  .willRespondWith(409, (reponse) =>
    reponse.headers({ 'Content-Type': 'application/problem+json' })
      .jsonBody({ detail: like("On tire pas pendant l'apéro") }))
```

Le front affiche `detail` sans le lire : il exige un texte, pas **ce** texte.

<div class="accent-badge mt-4">L'API peut corriger une faute d'orthographe sans casser personne</div>

---
layout: correction
enonce: histoires/07, partie 3
---

# Qui se sert de quoi ?

<QuiSeSertDeQuoi />

<div class="mt-5">

- **Retirer `nbGalinettes`** : le front casse, l'alerte non
- **Renommer `status`** : les deux cassent
- **Supprimer `GET /parties/{id}/status`** : personne ne casse, aucun contrat ne le demande

</div>

<div class="accent-badge mt-4">Personne n'a eu à ouvrir le code du front</div>

---
codeSlide: true
---

# Peut-on livrer ?

```mermaid {scale: 0.95}
flowchart LR
    conso["Alerte 1.0<br/>Front 1.0"]:::conso -->|"leurs contrats"| broker["<b>Pact Broker</b><br/>qui attend quoi,<br/>vérifié par qui,<br/>en production où"]:::fichier
    api["Bouchonnois 2.0"]:::api -->|"ses vérifications"| broker
    broker -->|"can-i-deploy ?"| ci["Oui, ou non"]:::fichier
    classDef conso fill:#f2c14e,stroke:#1b3b32,color:#10241f
    classDef api fill:#1b3b32,stroke:#10241f,color:#faf7f0
    classDef fichier fill:#faf7f0,stroke:#dd7a4c,color:#10241f
    linkStyle default stroke:#1b3b32,stroke-width:2px
```

Un contrat vérifié hier ne dit pas **quelle version** tourne en production aujourd'hui.

<a href="https://docs.pact.io/pact_broker/can_i_deploy" target="_blank" class="link-preview link-preview-sm mt-6 w-fit">
  <div class="link-preview-title">can-i-deploy</div>
  <div class="link-preview-url">docs.pact.io/pact_broker/can_i_deploy</div>
</a>

---
layout: atelier
enonce: histoires/07, partie 4
lien: 07.le-bon-test-tient-parole/enonce.md#ta-mission-partie-4--peut-on-livrer-
---

# Demander la permission

1. Démarre le broker, publie tes contrats
2. Vérifie l'API `1.0`, déclare tout en production
3. Renomme `Status`, vérifie la `2.0`, pose la question :

```bash
docker compose run --rm pact broker can-i-deploy \
  --pacticipant=Bouchonnois --version=2.0 --to-environment=production
```

4. L'équipe tient à son `Statut` : quelles livraisons, dans quel ordre ?

<!--
Durée indicative : 35 min

Plan B si les images Docker ne se téléchargent pas : faire la question 4 au tableau, elle ne demande aucun outil.
-->

---
layout: correction
enonce: histoires/07, partie 4
---

# Computer says no

```text
$ can-i-deploy --pacticipant=Bouchonnois --version=2.0 --to-environment=production

Computer says no ¯\_(ツ)_/¯
```

<img src="/07.le-bon-test-tient-parole/matrice.webp" alt="La matrice du Pact Broker : Alerte 1.0 en production est vérifiée avec Bouchonnois 1.0, mais pas avec Bouchonnois 2.0" class="w-4/5 mt-3" />

<div class="mt-3">

La matrice du broker : la `1.0` va avec l'alerte en production, la `2.0` **non**.

</div>

<!--
Capture du vrai broker, avec les contrats du corrigé. Même résultat pour le front.
-->

---
layout: correction
enonce: histoires/07, partie 4
---

# Renommer sans casser personne

<RenommerSansCasser />

<div class="accent-badge mt-5">C'est le contrat qui dit quand l'étape 3 est possible</div>

<a href="https://martinfowler.com/bliki/ParallelChange.html" target="_blank" class="link-preview link-preview-sm absolute bottom-6 right-6">
  <div class="link-preview-title">Parallel Change</div>
  <div class="link-preview-url">martinfowler.com/bliki/ParallelChange.html</div>
</a>

---
layout: section
---

# Débrief

- Un contrat vert prouve-t-il que l'alerte donne le **bon** conseil ?
- L'API publie déjà sa description OpenAPI. Que disent les contrats de plus ?
- Une seule équipe, un seul dépôt : les contrats valent-ils leur coût ici ?
- Et face à des milliers de consommateurs inconnus ?

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-6 text-lg space-y-3">

- Un **fake** écrit à la main ne prouve que ce que tu crois de l'autre
- Un contrat, c'est un fake que l'API **vérifie**
- Le consommateur demande **ce dont il se sert**, rien de plus
- Le fournisseur sait **qui** il casse, avant de livrer
- Un contrat trop souple ment, comme n'importe quel test

</div>

<div class="accent-badge mt-10">Le bon test tient parole, même quand l'autre équipe n'est pas là</div>
