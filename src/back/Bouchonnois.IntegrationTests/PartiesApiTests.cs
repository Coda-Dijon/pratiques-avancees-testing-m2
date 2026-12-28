using System.Net;
using System.Net.Http.Json;
using Bouchonnois.Api;
using Bouchonnois.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Bouchonnois.IntegrationTests;

[Collection(BouchonnoisCollection.Nom)]
public class PartiesApiTests
{
    private readonly BouchonnoisFixture _bouchonnois;
    private readonly HttpClient _client;

    public PartiesApiTests(BouchonnoisFixture bouchonnois)
    {
        _bouchonnois = bouchonnois;
        _bouchonnois.Maintenant = new DateTime(2024, 4, 25, 9, 0, 0);
        _client = bouchonnois.CreateClient();
    }

    [Fact]
    public async Task DéroulerUnePartie()
    {
        var id = await Démarrer();

        await Après(10, () => Poster(id, "tirer", new TirDuChasseur("Dédé")));
        await Après(30, () => Poster(id, "tirer-sur-une-galinette", new TirDuChasseur("Robert")));
        await Après(20, () => Poster(id, "apero"));
        await Après(60, () => Poster(id, "reprise"));
        var fin = await Après(30, () => Poster(id, "fin"));

        Check.That((await fin.Content.ReadFromJsonAsync<PartieFinie>())!.Vainqueur).IsEqualTo("Robert");
        Check.That(await _client.GetStringAsync($"/parties/{id}/status")).IsEqualTo(
            """
            11:30 - La partie de chasse est terminée, vainqueur : Robert - 1 galinettes
            11:00 - Reprise de la chasse
            10:00 - Petit apéro
            09:40 - Robert tire sur une galinette
            09:10 - Dédé tire
            09:00 - La partie de chasse commence à Pitibon sur Sauldre avec Dédé (20 balles), Robert (12 balles)
            """);

        var partie = await _client.GetFromJsonAsync<DétailDePartie>($"/parties/{id}");
        Check.That(partie!.Status).IsEqualTo("Terminée");
        Check.That(partie.Terrain).IsEqualTo(new TerrainDeChasse("Pitibon sur Sauldre", 3));
        Check.That(partie.Chasseurs).ContainsExactly(
            new ÉtatDuChasseur("Dédé", 19, 0),
            new ÉtatDuChasseur("Robert", 11, 1));
        Check.That(partie.Debut).IsEqualTo(new DateTime(2024, 4, 25, 9, 0, 0));

        var journal = await _client.GetFromJsonAsync<List<Événement>>($"/parties/{id}/journal");
        Check.That(journal).HasSize(6);
        Check.That(journal![1]).IsEqualTo(new Événement(new DateTime(2024, 4, 25, 9, 10, 0), "Dédé tire"));
    }

    [Fact]
    public async Task ListerLesParties()
    {
        var id = await Démarrer();
        await Après(90, () => Poster(id, "apero"));

        var parties = await _client.GetFromJsonAsync<List<RésuméDePartie>>("/parties");

        Check.That(parties!.Single(p => p.Id == id))
            .IsEqualTo(new RésuméDePartie(
                id, "Pitibon sur Sauldre", 4, "Apéro", 2,
                Debut: new DateTime(2024, 4, 25, 9, 0, 0),
                DernierEvenement: new DateTime(2024, 4, 25, 10, 30, 0)));
    }

    [Fact]
    public async Task UnRefusMétierDevientUnConflitEtLaisseUneTrace()
    {
        var id = await Démarrer();
        await Poster(id, "apero");

        var refus = await Poster(id, "tirer", new TirDuChasseur("Dédé"));

        await Vérifier(refus, HttpStatusCode.Conflict, "On tire pas pendant l'apéro, c'est sacré !!!");
        Check.That(await _client.GetStringAsync($"/parties/{id}/status")).Contains("Dédé veut tirer");
    }

    [Fact]
    public async Task UnChasseurRejointLaPartieUneSeuleFois()
    {
        var id = await Démarrer();
        var raymond = new ChasseurArmé("Raymond", 6);

        var arrivée = await _client.PostAsJsonAsync($"/parties/{id}/chasseurs", raymond);
        var retour = await _client.PostAsJsonAsync($"/parties/{id}/chasseurs", raymond);

        Check.That(arrivée.StatusCode).IsEqualTo(HttpStatusCode.NoContent);
        await Vérifier(retour, HttpStatusCode.Conflict, "Raymond est déjà dans la partie");
        Check.That((await _client.GetFromJsonAsync<DétailDePartie>($"/parties/{id}"))!.Chasseurs)
            .ContainsExactly(
                new ÉtatDuChasseur("Dédé", 20, 0),
                new ÉtatDuChasseur("Robert", 12, 0),
                new ÉtatDuChasseur("Raymond", 6, 0));
    }

    [Fact]
    public async Task TerminerUnePartieInconnueEstIntrouvable()
        => await Vérifier(
            await Poster(Guid.NewGuid(), "fin"),
            HttpStatusCode.NotFound, "Cette partie de chasse n'existe pas");

    [Fact]
    public async Task UnePartieInconnueEstIntrouvable()
        => await Vérifier(
            await _client.GetAsync($"/parties/{Guid.NewGuid()}"),
            HttpStatusCode.NotFound, "Cette partie de chasse n'existe pas");

    [Fact]
    public async Task UneDemandeInvalideEstRefusée()
        => await Vérifier(
            await _client.PostAsJsonAsync("/parties", new DémarrerUnePartie(new TerrainDeChasse("Pitibon", 0), [])),
            HttpStatusCode.BadRequest, "Impossible de démarrer une partie sans galinettes");

    [Fact]
    public async Task UneDemandeIncomplèteEstRefusée()
    {
        var réponse = await _client.PostAsJsonAsync("/parties", new { Terrain = new TerrainDeChasse("Pitibon", 3) });

        Check.That(réponse.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        Check.That((await réponse.Content.ReadFromJsonAsync<ProblemDetails>())!.Status).IsEqualTo(400);
    }

    [Fact]
    public async Task UnNomAvecUnCaractèreNulEstRefusé()
    {
        var réponse = await _client.PostAsJsonAsync("/parties",
            new DémarrerUnePartie(new TerrainDeChasse("Pitibon", 3), [new ChasseurArmé("Dé\0dé", 20)]));

        Check.That(réponse.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DesHomonymesSontRefusés()
        => await Vérifier(
            await _client.PostAsJsonAsync("/parties", new DémarrerUnePartie(
                new TerrainDeChasse("Pitibon", 3), [new ChasseurArmé("Dédé", 20), new ChasseurArmé("Dédé", 8)])),
            HttpStatusCode.BadRequest, "Impossible de démarrer une partie avec deux chasseurs du même nom");

    private async Task<Guid> Démarrer()
    {
        var réponse = await _client.PostAsJsonAsync("/parties", new DémarrerUnePartie(
            new TerrainDeChasse("Pitibon sur Sauldre", 4),
            [new ChasseurArmé("Dédé", 20), new ChasseurArmé("Robert", 12)]));

        Check.That(réponse.StatusCode).IsEqualTo(HttpStatusCode.Created);
        return (await réponse.Content.ReadFromJsonAsync<PartieDémarrée>())!.Id;
    }

    private async Task<HttpResponseMessage> Après(int minutes, Func<Task<HttpResponseMessage>> action)
    {
        _bouchonnois.Maintenant = _bouchonnois.Maintenant.AddMinutes(minutes);
        var réponse = await action();

        Check.That(réponse.IsSuccessStatusCode).IsTrue();
        return réponse;
    }

    private Task<HttpResponseMessage> Poster(Guid id, string action, TirDuChasseur? tir = null)
        => _client.PostAsync($"/parties/{id}/{action}", tir is null ? null : JsonContent.Create(tir));

    private static async Task Vérifier(HttpResponseMessage réponse, HttpStatusCode status, string message)
    {
        Check.That(réponse.StatusCode).IsEqualTo(status);
        Check.That((await réponse.Content.ReadFromJsonAsync<ProblemDetails>())!.Detail).IsEqualTo(message);
    }
}
