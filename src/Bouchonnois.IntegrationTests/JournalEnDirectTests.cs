using System.Net.Http.Json;
using System.Threading.Channels;
using Bouchonnois.Api;
using Microsoft.AspNetCore.SignalR.Client;

namespace Bouchonnois.IntegrationTests;

[Collection(BouchonnoisCollection.Nom)]
public class JournalEnDirectTests(BouchonnoisFixture bouchonnois) : IAsyncLifetime
{
    private readonly HttpClient _client = bouchonnois.CreateClient();
    private readonly Channel<List<Événement>> _journaux = Channel.CreateUnbounded<List<Événement>>();
    private readonly HubConnection _connexion = new HubConnectionBuilder()
        .WithUrl(new Uri(bouchonnois.Server.BaseAddress, "hubs/journal"),
            options => options.HttpMessageHandlerFactory = _ => bouchonnois.Server.CreateHandler())
        .Build();

    public Task InitializeAsync()
    {
        _connexion.On<List<Événement>>("JournalMisAJour", journal => _journaux.Writer.TryWrite(journal));
        return _connexion.StartAsync();
    }

    public async Task DisposeAsync() => await _connexion.DisposeAsync();

    [Fact]
    public async Task UnTirEstDiffuséÀCeuxQuiSuiventLaPartie()
    {
        var id = await Démarrer();
        await _connexion.InvokeAsync("Suivre", id);

        await Tirer(id);

        Check.That((await ProchainJournal()).Last().Message).IsEqualTo("Dédé tire");
    }

    [Fact]
    public async Task UnTirRefuséEstDiffuséAussi()
    {
        var id = await Démarrer();
        await Tirer(id);
        await _connexion.InvokeAsync("Suivre", id);

        await Tirer(id);

        Check.That((await ProchainJournal()).Last().Message)
            .IsEqualTo("Dédé tire -> T'as plus de balles mon vieux, chasse à la main");
    }

    [Fact]
    public async Task OnNeReçoitQueLeJournalDeLaPartieSuivie()
    {
        var suivie = await Démarrer("Pitibon sur Sauldre");
        var autre = await Démarrer("Forêt de Sologne");
        await _connexion.InvokeAsync("Suivre", suivie);

        await Tirer(autre);
        await Tirer(suivie);

        Check.That((await ProchainJournal()).First().Message).Contains("Pitibon sur Sauldre");
    }

    private async Task<Guid> Démarrer(string terrain = "Pitibon sur Sauldre")
    {
        var réponse = await _client.PostAsJsonAsync("/parties",
            new DémarrerUnePartie(new TerrainDeChasse(terrain, 4), [new ChasseurArmé("Dédé", 1)]));
        return (await réponse.Content.ReadFromJsonAsync<PartieDémarrée>())!.Id;
    }

    private Task Tirer(Guid id) => _client.PostAsJsonAsync($"/parties/{id}/tirer", new TirDuChasseur("Dédé"));

    private async Task<List<Événement>> ProchainJournal()
        => await _journaux.Reader.ReadAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10));
}
