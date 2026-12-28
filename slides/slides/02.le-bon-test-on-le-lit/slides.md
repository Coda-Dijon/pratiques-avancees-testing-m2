---
routeAlias: histoire-2
layout: image
image: /02.le-bon-test-on-le-lit/le-bon-test-on-le-lit.webp
---

---
layout: statement
---

# "Any fool can write code that a computer can understand. Good programmers write code that humans can understand."

Martin Fowler

---
codeSlide: true
---

# Un test qu'il faut déchiffrer

On a tué nos mutants. `Events` est vérifié partout, `Stryker` est content. 

Regardons `AvecUnChasseurAyantDesBallesEtAssezDeGalinettesSurLeTerrain` une fois corrigé :

```csharp {all|17-25|27|29-37}{maxHeight:'340px'}
public class PartieDeChasseServiceTests
{
    private static readonly DateTime Now = new(2024, 6, 6, 14, 50, 45);
    private static readonly Func<DateTime> TimeProvider = () => Now;

    private static void AssertLastEvent(PartieDeChasse partieDeChasse, string expectedMessage)
    {
        Check.That(partieDeChasse.Events).HasSize(1);
        Check.That(partieDeChasse.Events[0]).IsEqualTo(new Event(Now, expectedMessage));
    }

    public class TirerSurUneGalinette
    {
        [Fact]
        public async Task AvecUnChasseurAyantDesBallesEtAssezDeGalinettesSurLeTerrain()
        {
            var id = Guid.NewGuid();
            var repository = new PartieDeChasseRepositoryForTests();
            repository.Add(new PartieDeChasse(id, new Terrain("Pitibon sur Sauldre") {NbGalinettes = 3},
            [
                new("Dédé") { BallesRestantes = 20 },
                new("Bernard") { BallesRestantes = 8 },
                new("Robert") { BallesRestantes = 12 }
            ]));
            var service = new PartieDeChasseService(repository, TimeProvider);

            await service.TirerSurUneGalinette(id, "Bernard");

            var savedPartieDeChasse = repository.SavedPartieDeChasse();
            Check.That(savedPartieDeChasse!.Id).IsEqualTo(id);
            Check.That(savedPartieDeChasse.Status).IsEqualTo(PartieStatus.EnCours);
            Check.That(savedPartieDeChasse.Terrain.Nom).IsEqualTo("Pitibon sur Sauldre");
            Check.That(savedPartieDeChasse.Terrain.NbGalinettes).IsEqualTo(2);
            Check.That(savedPartieDeChasse.Chasseurs).HasSize(3);
            // ... 8 lignes de Check.That sur Dédé, Bernard, Robert

            AssertLastEvent(savedPartieDeChasse, "Bernard tire sur une galinette");
        }
    }
}
```

---
layout: atelier
enonce: histoires/02, partie 1
lien: 02.le-bon-test-on-le-lit/enonce.md#ta-mission-partie-1
---

# Chronomètre-toi

Choisis 3 tests dans `PartieDeChasseServiceTests.cs` : un cas heureux, un cas d'erreur, un `TerminerLaPartieDeChasse`.

- En combien de temps peux-tu dire ce que chacun prouve, **en une phrase** ?
- Dans l'`Arrange`, qu'est-ce qui compte vraiment ?
- Dans les assertions, combien de lignes parlent du comportement testé ?

<!--
Durée indicative : 20 min
-->

---
layout: statement
---

# Comment améliorer la lisibilité de nos tests ?

<div class="accent-badge mt-6">Un bon test se lit / comprend en 5 secondes</div>

---
codeSlide: true
---

# Test Data Builders

> Un petit truc facile à mettre en place

<div class="grid grid-cols-2 gap-8 mt-4">

<div class="flex flex-col gap-4">

Sans builder :

```csharp
var address = new Address(
    "Rue Sainte Catherine",
    "Bordeaux",
    new PostalCode("33000", "1 Bis"));
```

<div class="accent-badge" v-click="1">Si le constructeur d'Address change, chaque test qui construit une Address doit changer</div>

</div>

<div class="flex flex-col gap-4" v-click="2">

Avec un `Test Data Builder` :

```csharp
var address = ANewAddress()
    .At("Bordeaux")
    .InStreet("Rue Sainte Catherine")
    .WithPostalCode(_ => _.WithNumber("1 Bis"))
    .Build();
```

<a href="https://blog.ploeh.dk/2017/08/15/test-data-builders-in-c/" target="_blank" class="link-preview link-preview-sm w-fit">
  <div class="link-preview-title">Test Data Builders in C#</div>
  <div class="link-preview-url">blog.ploeh.dk/2017/08/15/test-data-builders-in-c</div>
</a>

</div>

</div>

---
codeSlide: true
---

# Le Builder : un point d'interception

<div class="flex items-center gap-12">

<div class="flex-1 min-w-0">

```csharp {all|28-29}{maxHeight:'320px'}
public class AddressBuilder
{
    private string _city = "Paris";
    private string _street = "";
    private PostalCodeBuilder _postalCode = new();

    public static AddressBuilder ANewAddress() => new();

    public AddressBuilder At(string city)
    {
        _city = city;
        return this;
    }

    public AddressBuilder InStreet(string street)
    {
        _street = street;
        return this;
    }

    public AddressBuilder WithPostalCode(
        Func<PostalCodeBuilder, PostalCodeBuilder> configure)
    {
        _postalCode = configure(_postalCode);
        return this;
    }

    // Seul endroit qui connaît la signature du constructeur d'Address
    public Address Build() => new(_street, _city, _postalCode.Build());
}
```

</div>

<div class="flex-shrink-0 w-72 text-lg" v-click="2">

Si `Address` gagne un champ, perd un champ, ou change l'ordre de ses paramètres : **un seul fichier à modifier**.

<div class="accent-badge mt-4" v-click="3">Pas de résistance aux refactorings</div>

</div>

</div>

---
layout: statement
---

# "This eliminates the irrelevant, and amplifies the essentials of the test."

Robert C. Martin

---
codeSlide: true
---

<div class="h-full flex items-center justify-center">

<div class="flex flex-col items-center gap-4 max-w-2xl">

# Object Mothers

Des méthodes statiques nommées qui construisent un objet "connu" et réutilisable, pour ne pas ressaisir ses détails dans chaque test :

```java
Address anAdressAtDijon = Addresses.Dijon();
```

<div class="accent-badge">Mais la moindre variation fait exploser le nombre de méthodes</div>

```java 
Address anAdressAtParis = Addresses.Paris();
Address anAdressAtLondon = Addresses.London();
Address anAdressAtRennes = Addresses.Rennes();
// ...
```

<div class="text-sm opacity-80">D'où l'intérêt de combiner Object Mother (points de départ nommés) et Builder (variations) - ce qu'on va faire dans le Bouchonnois.</div>

<a href="http://www.natpryce.com/articles/000714.html" target="_blank" class="link-preview link-preview-sm mt-2">
  <div class="link-preview-title">Test Data Builders vs Object Mother</div>
  <div class="link-preview-url">natpryce.com/articles/000714.html</div>
</a>

</div>

</div>

---
codeSlide: true
---

# Ce qu'on voudrait pouvoir écrire

```csharp
UnePartieDeChasseDuBouchonnois()
    .SurUnTerrainRicheEnGalinettes()
    .Avec(Dédé(), Bernard(), Robert())
```

<div class="mt-8 text-lg">

On écrit d'abord la phrase, elle ne compile pas, puis on laisse l'IDE **générer le code** à partir de l'usage.

</div>

<a href="https://xtrem-tdd.netlify.app/Flavours/generate-code-from-usage" target="_blank" class="link-preview link-preview-sm mt-6 w-fit">
  <div class="link-preview-title">Generate Code From Usage</div>
  <div class="link-preview-url">xtrem-tdd.netlify.app/Flavours/generate-code-from-usage</div>
</a>

<!--
Démo, 10 min :
1. Partir de `AvecUnChasseurAyantDesBallesEtAssezDeGalinettesSurLeTerrain`
2. Écrire la phrase ci-dessus à la place de l'Arrange
3. Générer `PartieDeChasseBuilder` puis `ChasseurBuilder` depuis l'IDE
4. S'arrêter à la première compilation réussie : la suite est l'atelier
-->

---
layout: section
---

# Ça vaut aussi pour les assertions !!!

<img src="/02.le-bon-test-on-le-lit/assertions.webp" class="mx-auto rounded-lg" />

---
codeSlide: true
---

# Premier réflexe : `Should` / `Have`

```csharp
savedPartieDeChasse.ShouldHaveChasseurWith("Bernard", ballesRestantes: 7, galinettes: 1);
savedPartieDeChasse.ShouldHaveGalinettesOnTerrain(2);
savedPartieDeChasse.ShouldHaveEmittedEvent(Now, "Bernard tire sur une galinette");
```

<div class="mt-8 text-lg max-w-2xl">

Déjà bien plus lisible qu'un bloc de `Check.That`. Mais `Should` / `Have` restent du vocabulaire de **testeur**, pas du vocabulaire **métier** - jamais dans la bouche d'un chasseur du Bouchonnois.

</div>

---
layout: section
---

<div class="text-lg space-y-4 max-w-3xl">

# Pourquoi ça compte vraiment ?

Chaînées, ces assertions se lisent comme une phrase qui décrit l'état attendu de la partie de chasse - pas comme une checklist technique.

C'est le nom de la méthode qui apparaît dans le message d'échec quand le test devient rouge :

```
at PartieDeChasseAssertions.ContientLeChasseurAvec(...)
```

<div class="accent-badge mt-4">Moins de traduction mentale entre l'échec et sa compréhension = moins de charge cognitive</div>

</div>

---
layout: atelier
enonce: histoires/02, partie 2
lien: 02.le-bon-test-on-le-lit/enonce.md#ta-mission-partie-2--rendre-le-fichier-lisible
---

# Rendre le fichier lisible

1. **Découpe** la classe de tests, avec une classe de base commune
2. Écris un `PartieDeChasseBuilder` et un `ChasseurBuilder`
3. Remplace les `Check.That` par des **assertions qui parlent métier**
4. **Vérifie tes outils** : casse le code à la main, ton assertion le voit-elle ?
5. Propage aux tests voisins

<div class="accent-badge mt-4">Petits pas : les tests restent verts à chaque étape</div>

<!--
Durée indicative : 1 h 30

- À 30 min : faire lire un builder à une autre équipe. Comprend-elle la phrase sans explication ?
- À 60 min : passer à l'étape 4 même si tout n'est pas propagé.
- Pour finir, relancer Stryker : le score ne doit pas bouger.
-->

---
codeSlide: true
---

# Avant, après

```csharp {all|4-8|10|12-15}{maxHeight:'380px'}
[Fact]
public async Task AvecUnChasseurAyantDesBallesEtAssezDeGalinettesSurLeTerrain()
{
    var partieDeChasse = AvecUnePartieDeChasseExistante(
        UnePartieDeChasseDuBouchonnois()
            .SurUnTerrainRicheEnGalinettes()
            .Avec(Dédé(), Bernard(), Robert())
    );

    await PartieDeChasseService.TirerSurUneGalinette(partieDeChasse.Id, "Bernard");

    Repository.SavedPartieDeChasse()!
        .ContientLeChasseurAvec("Bernard", ballesRestantes: 7, galinettes: 1)
        .ContientLesGalinettes(2)
        .AÉmisLÉvénement(Now, "Bernard tire sur une galinette");
}
```

<div class="accent-badge mt-6">Une seule des nombreuses solutions possibles : compare avec la tienne</div>

---
layout: correction
enonce: histoires/02, partie 2
---

# Derrière la phrase : un builder, une assertion

```csharp
public class ChasseurBuilder
{
    // Object Mothers
    public static ChasseurBuilder Dédé() => new("Dédé", ballesRestantes: 20);
    public static ChasseurBuilder Bernard() => new("Bernard", ballesRestantes: 8);

    public ChasseurBuilder SansBalles()
    {
        _ballesRestantes = 0;
        return this;
    }
}
```

```csharp
internal static PartieDeChasse ContientLesGalinettes(this PartieDeChasse partieDeChasse, int nbGalinettes)
{
    Check.That(partieDeChasse.Terrain.NbGalinettes).IsEqualTo(nbGalinettes);
    return partieDeChasse; // pour enchaîner la suite de la phrase
}
```

---
layout: section
---

# Débrief

- Échange ton écran avec une autre équipe : que prouve ce test, en 5 secondes ?
- Quels noms viennent du métier, lesquels viennent du testeur ?
- Le nouveau test vérifie **moins** de choses que l'ancien. Qu'a-t-on perdu ? Est-ce grave ?
- `Given / When / Then` : gain de lisibilité, ou un langage de plus à maintenir ?

---
codeSlide: true
---

# Ce qu'il faut retenir

<div class="mt-4 text-lg space-y-2">

- **Test Data Builders + Object Mothers** : cachent le bruit de l'`Arrange`, ne laissent apparaître que ce qui compte pour le test
- **Assertions métier** (`ContientLeChasseurAvec`, `AÉmisLÉvénement`, ...) : le nom de la méthode devient le message d'erreur quand le test échoue

</div>

<div class="accent-badge mt-6">

Élimine ce qui n'est pas pertinent, et amplifie l'essentiel du test.

</div>
