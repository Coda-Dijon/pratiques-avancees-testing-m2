---
routeAlias: anatomie
layout: statement
---

# Avant d'aller plus loin : de quoi est fait un bon test ?

---
layout: atelier
---

# Dissection

Ouvre `PartieDeChasseServiceTests.cs` et choisis un test au hasard. À deux, retrouvez :

- ce qui prépare le **contexte**
- l'**action** testée
- ce qui est **vérifié**

Puis : que faudrait-il casser dans le code pour que ce test devienne rouge ?

<!--
Durée indicative : 10 min

La dernière question prépare l'histoire 1. Ne pas y répondre, laisser le doute.
-->

---
codeSlide: true
---

# Anatomie d'un test

```csharp {all|4|6-12|14-15|17-18}{maxHeight:'380px'}
public class Tirer
{
    [Fact]
    public void EchoueCarLeChasseurNestPasDansLaPartie()
    {
        // Arrange : le contexte
        var id = Guid.NewGuid();
        var repository = new PartieDeChasseRepositoryForTests();
        repository.Add(new PartieDeChasse(id, new Terrain("Pitibon sur Sauldre") { NbGalinettes = 3 },
            [new("Dédé") { BallesRestantes = 20 }]));
        var service = new PartieDeChasseService(repository, () => DateTime.Now);

        // Act : une seule action
        var chasseurInconnuVeutTirer = () => service.Tirer(id, "Chasseur inconnu");

        // Assert : le résultat attendu
        Check.ThatCode(chasseurInconnuVeutTirer).Throws<ChasseurInconnu>();
    }
}
```

---
layout: image
image: /good-ut.webp
---

---
layout: atelier
---

# Ship It du Bouchonnois

<div class="grid grid-cols-2 gap-8 items-center text-base">

<div>

Un fusil, c'est un test. Un oiseau, c'est un bug : plus on l'arrête **tard**, plus il coûte **cher**.

1. Répartissez vos **10 fusils** entre les trois types de tests
2. Cliquez sur **Ship It !** et observez les oiseaux
3. Ajustez votre stratégie pour **réduire le coût**

Quelle répartition coûte le moins cher ? **Pourquoi ?**

</div>

<div>

<a href="https://ythirion.github.io/outils-du-bouchonnois/ship-it/" target="_blank"><img src="/anatomie-dun-test/ship-it.webp" alt="Ship It du Bouchonnois, le jeu de la pyramide des tests (ouvrir le jeu)" class="rounded-lg" /></a>

<a href="https://ythirion.github.io/outils-du-bouchonnois/ship-it/" target="_blank" class="link-preview link-preview-sm mt-4">
  <div class="link-preview-title">Jouer à Ship It du Bouchonnois</div>
  <div class="link-preview-url">ythirion.github.io/outils-du-bouchonnois/ship-it</div>
</a>

</div>

</div>

<!--
Durée indicative : 15 min

En binôme. Faire noter le coût de chaque essai, puis comparer les stratégies.
Pour lancer la discussion : le jeu fixe le prix des tests et des bugs. Sur vos projets, quels chiffres seraient différents ?
-->

---
codeSlide: true
---

# On ne peut pas tout avoir

<div class="grid grid-cols-3 gap-6 mt-8 text-base">

<div>

### Bout en bout

Protège bien des régressions, résiste au refactoring

**Lent**

</div>

<div>

### Trop simple

Rapide, résiste au refactoring

**Ne détecte presque rien**

</div>

<div>

### Collé au code

Rapide, détecte les régressions

**Casse au moindre refactoring**

</div>

</div>

<div class="mt-10 text-lg">

Protection, résistance et rapidité se paient l'une l'autre. La maintenabilité, elle, ne se négocie pas.

</div>

<div class="accent-badge mt-6">Vladimir Khorikov, Unit Testing: Principles, Practices, and Patterns</div>

---
codeSlide: true
---

# Les tests d'exemples : ce qu'ils apportent, ce qu'ils taisent

<div class="grid grid-cols-2 gap-10 mt-6 text-lg">

<div>

### Ils apportent

- Une documentation qui s'exécute
- Un retour en quelques millisecondes
- Un cas concret, facile à discuter avec le métier

</div>

<div v-click>

### Ils taisent

- Ce qu'on a **oublié de vérifier** → histoire 1
- Ce qu'on **n'arrive plus à lire** → histoires 2 et 3
- Les cas auxquels **on n'a pas pensé** → histoire 4
- La **structure** du code → histoire 5

</div>

</div>
