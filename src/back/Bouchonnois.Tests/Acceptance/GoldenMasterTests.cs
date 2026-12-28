namespace Bouchonnois.Tests.Acceptance;

/// <summary>
/// Capture ce que fait le système aujourd'hui, pour toutes les combinaisons qui changent son comportement.
/// Ces fichiers ne disent pas si c'est juste : ils disent si ça a changé.
/// </summary>
public class GoldenMasterTests
{
    private const string PartieInconnue = "Partie inconnue";

    private static readonly string[] Situations =
        [PartieInconnue, .. Enum.GetNames<PartieStatus>()];

    private static readonly int[] Galinettes = [0, 3];
    private static readonly int[] Balles = [0, 8];
    private static readonly string[] QuiTire = [Chasseurs.Bernard, Chasseurs.ChasseurInconnu];

    [Fact]
    public Task Tirer()
        => Combination().Verify(
            (situation, galinettes, balles, chasseur) => Exécuter(
                situation, galinettes, balles, (service, id) => service.Tirer(id, chasseur)),
            Situations, Galinettes, Balles, QuiTire);

    [Fact]
    public Task TirerSurUneGalinette()
        => Combination().Verify(
            (situation, galinettes, balles, chasseur) => Exécuter(
                situation, galinettes, balles, (service, id) => service.TirerSurUneGalinette(id, chasseur)),
            Situations, Galinettes, Balles, QuiTire);

    [Fact]
    public Task PrendreLapéro()
        => Combination().Verify(
            situation => Exécuter(situation, 3, 8, (service, id) => service.PrendreLapéro(id)), Situations);

    [Fact]
    public Task ReprendreLaPartie()
        => Combination().Verify(
            situation => Exécuter(situation, 3, 8, (service, id) => service.ReprendreLaPartie(id)), Situations);

    [Fact]
    public Task TerminerLaPartie()
        => Combination().Verify(
            situation => Exécuter(situation, 3, 8, (service, id) => service.TerminerLaPartie(id)), Situations);

    private static async Task<string> Exécuter(
        string situation,
        int galinettes,
        int balles,
        Func<PartieDeChasseService, Guid, Task> action)
    {
        var repository = new PartieDeChasseRepositoryForTests();
        var service = new PartieDeChasseService(repository, () => new DateTime(2024, 4, 25, 9, 0, 0, DateTimeKind.Utc));
        var partie = new PartieDeChasse(
            Guid.NewGuid(),
            new Terrain("Pitibon sur Sauldre") {NbGalinettes = galinettes},
            [new Chasseur(Chasseurs.Bernard) {BallesRestantes = balles}]);

        if (situation != PartieInconnue)
        {
            partie.Status = Enum.Parse<PartieStatus>(situation);
            repository.Add(partie);
        }

        var résultat = "ok";

        try
        {
            await action(service, partie.Id);
        }
        catch (Exception e)
        {
            résultat = e.GetType().Name;
        }

        return $"{résultat} | {Décrire(repository.SavedPartieDeChasse())}";
    }

    private static string Décrire(PartieDeChasse? partie)
    {
        if (partie is null)
        {
            return "rien n'est sauvegardé";
        }

        var bernard = partie.Chasseurs.Single();

        return $"{partie.Status}, terrain : {partie.Terrain.NbGalinettes}, " +
               $"Bernard : {bernard.BallesRestantes} balles et {bernard.NbGalinettes} galinettes, " +
               $"journal : {string.Join(" / ", partie.Events)}";
    }
}
