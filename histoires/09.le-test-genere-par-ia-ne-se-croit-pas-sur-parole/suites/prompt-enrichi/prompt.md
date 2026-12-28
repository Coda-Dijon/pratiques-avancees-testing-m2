Écris les tests de `Tirer` et `TirerSurUneGalinette`, dans `PartieDeChasseService`.

# Ce que le métier attend
- Un tir retire une balle au chasseur qui tire, et ne change rien pour les autres.
- Toucher une galinette en retire une du terrain, et la donne au chasseur.
- Sans balle, on ne tire pas. Sans galinette sur le terrain, on n'en touche pas.
- Pendant l'apéro ou une fois la partie terminée, tout tir est refusé pour cette raison, et la tentative est notée dans les événements.
- Un refus ne change ni les balles, ni les galinettes.

Ces règles font foi, pas le code. Si le code en contredit une, garde le test rouge et signale-le : n'adapte pas le test.

# Comment
- Cas : Example Mapping. Pour chaque règle, des exemples acceptés et des exemples refusés.
- Données : Test Data Builder (Nat Pryce). Le test ne montre que ce qui compte pour lui.
- Repository : un Fake, pas de mock.
- Invariants : Property-Based Testing, avec FsCheck.
- Forme : Arrange, Act, Assert. Un comportement par test, nommé par une phrase du métier, en français.
- Assertions : NFluent, avec des assertions du domaine plutôt qu'une liste de champs.

# Tu as fini quand
- Mutation Testing : `dotnet stryker`, depuis `Bouchonnois.Tests`, ne laisse aucun mutant survivant dans ces deux méthodes. S'il en reste, explique pourquoi.
- Tu n'as pas modifié le code de `Bouchonnois`.
- Tu m'as listé les tests rouges, et les questions à poser au métier.
