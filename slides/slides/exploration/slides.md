---
routeAlias: exploration
layout: statement
---

# On vient de te confier ce système. Par quoi tu commences ?

---
layout: section
---

<div class="flex items-center gap-12">

<div class="flex-1">

# Outside-in : de l'extérieur vers le code

1. **À quoi ça sert ?** Le besoin, les utilisateurs
2. **Comment ça tourne ?** On le lance, on s'en sert
3. **De quoi c'est fait ?** Conteneurs, projets, dépendances
4. **Dans quel état ?** Build, tests, couverture, historique
5. **Où regarder ?** Seulement maintenant, le code

</div>

<a href="https://canva.link/4b9mxwe0oxw67js" target="_blank" class="flex-shrink-0">
  <img src="/outside-in-discovery.webp" class="w-72 rounded-lg" />
</a>

</div>

---
codeSlide: true
---

<div class="relative h-full flex items-center justify-center">

<img src="/example-mapping.webp" class="max-h-full max-w-full object-contain rounded-lg" />

<a href="https://xtrem-tdd.netlify.app/Flavours/Practices/example-mapping" target="_blank" class="link-preview link-preview-sm absolute top-1 right-1">
  <div class="link-preview-title">Example Mapping</div>
  <div class="link-preview-url">xtrem-tdd.netlify.app/Flavours/Practices/example-mapping</div>
</a>

</div>

<!--
Jaune : la story. Bleu : les règles. Vert : les exemples. Rouge : les questions restées ouvertes.
Faire lire une règle et un exemple à voix haute, puis demander : lequel des deux ressemble à un test ?
-->

---
codeSlide: true
---

# Lancer le système

```bash
cd src
docker compose up --build
```

<div class="mt-6">

| Quoi | Où |
|---|---|
| L'application | `localhost:3000` |
| L'API et sa documentation | `localhost:8080/scalar` |
| L'alerte aux habitants | `localhost:8081/alertes` |
| Postgres | `localhost:5432` |

</div>

<div class="accent-badge mt-8">Démarrez une partie, jouez-la jusqu'au bout, essayez de tricher</div>

<!--
Plan B si Docker ne démarre pas sur un poste : se regrouper. L'histoire 1 n'a pas besoin de Docker.
-->

---
layout: atelier
---

# Enquête sur le Bouchonnois

Par équipe de 3 ou 4, tout ce que vous affirmez doit avoir une **preuve**.

- **Le métier** : quelles règles de l'Example Mapping retrouvez-vous dans l'application ?
- **L'architecture** : quel composant appelle quel autre ? Dessinez-la avant d'ouvrir le `README`
- **Les tests** : combien, de quelle sorte, en combien de temps ?
- **L'état du code** : couverture, dépendances, fichiers les plus gros et les plus imbriqués

<div class="accent-badge mt-6">Livrable : une feuille A3, et les 3 risques que vous signaleriez au client</div>

<!--
Durée indicative : 1 h 15

À mi-parcours, demander à chaque équipe : « qu'est-ce que vous n'avez pas encore lancé ? »
-->

---
layout: atelier
---

# Restitution

Chaque équipe a 5 minutes, puis 3 minutes de questions :

- votre schéma d'architecture
- vos 3 risques, avec leur preuve
- une chose que vous ne comprenez toujours pas

<!--
Durée indicative : 45 min

Noter les risques au tableau. On les coche au fil du module, quand une technique les attrape.
-->

---
layout: section
---

# Ce qui tourne

<div class="mermaid-fit">

```mermaid {scale: 0.8}
flowchart LR
    chasseur([Chasseur]):::personne --> front
    habitant([Habitant]):::personne --> alerte
    subgraph systeme[Système du Bouchonnois]
        front["Front :3000<br/>React"]:::conteneur
        alerte["Alerte.Api :8081<br/>ASP.NET Core"]:::conteneur
        api["Bouchonnois.Api :8080<br/>ASP.NET Core, SignalR"]:::conteneur
        postgres[("Postgres :5432")]:::conteneur
    end
    front -->|"HTTP + SignalR"| api
    alerte -->|"HTTP"| api
    api -->|SQL| postgres
    classDef personne fill:#f2c14e,stroke:#10241f,color:#10241f
    classDef conteneur fill:#d5e8d4,stroke:#10241f,color:#10241f
    style systeme fill:#faf7f0,stroke:#f2c14e,color:#10241f
```

</div>

Les niveaux suivants du modèle C4 sont dans le `README`

---
codeSlide: true
---

# Il ressemble à quoi, le code ?

```csharp {all|10,15,24}{maxHeight:'350px'}
public async Task TirerSurUneGalinette(Guid id, string chasseur)
{
    ...
    if (partieDeChasse.Terrain.NbGalinettes != 0)
    {
        if (partieDeChasse.Status != PartieStatus.Apéro)
        {
            if (partieDeChasse.Status != PartieStatus.Terminée)
            {
                if (partieDeChasse.Chasseurs.Exists(c => c.Nom == chasseur))
                {
                    var chasseurQuiTire = partieDeChasse.Chasseurs.First(c => c.Nom == chasseur);

                    if (chasseurQuiTire.BallesRestantes == 0)
                    {
                        ...
                        throw new TasPlusDeBallesMonVieuxChasseALaMain();
                    }
                    ...
                }
                else
                {
                    throw new ChasseurInconnu(chasseur);
                }
            }
            else { ... }
        }
        else { ... }
    }
    else { ... }

    await _repository.Save(partieDeChasse);
}
```

<div class="accent-badge mt-4">Pour le refactorer sereinement, il faut un filet de sécurité</div>

---
layout: section
---

# Les tests, notre filet de sécurité

<div class="text-lg space-y-4 max-w-3xl">

Sans effort, un code ne fait que se dégrader : c'est l'**entropie**.

Pour la combattre, il faut **refactorer** en permanence... et pour refactorer sereinement, il faut un filet de sécurité qui nous prévient dès qu'on casse un comportement : **les tests**.

<div class="accent-badge mt-4">Mais peut-on faire confiance aux tests actuels ?</div>

</div>
