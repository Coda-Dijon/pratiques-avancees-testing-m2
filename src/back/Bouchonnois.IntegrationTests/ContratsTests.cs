using Bouchonnois.Domain;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using PactNet;
using PactNet.Output.Xunit;
using PactNet.Verifier;
using Xunit.Abstractions;

namespace Bouchonnois.IntegrationTests;

/// <summary>L'API rejoue les requêtes de ses consommateurs, et compare ses réponses à leurs attentes</summary>
public class ContratsTests(BouchonnoisSurUnVraiPort bouchonnois, ITestOutputHelper output)
    : IClassFixture<BouchonnoisSurUnVraiPort>
{
    [Fact]
    public void LApiRespecteLesContratsDeSesConsommateurs()
    {
        using var vérificateur = new PactVerifier("Bouchonnois", new PactVerifierConfig
        {
            Outputters = [new XunitOutput(output)]
        });

        Contrats(vérificateur.WithHttpEndpoint(bouchonnois.Adresse))
            .WithProviderStateUrl(new Uri(bouchonnois.Adresse, SituationsDeDépart.Chemin))
            .Verify();
    }

    // Par défaut, les fichiers du dépôt. Avec un broker, les contrats en production et ceux de main,
    // et le résultat est publié pour can-i-deploy
    private static IPactVerifierSource Contrats(IPactVerifier vérificateur)
        => Environment.GetEnvironmentVariable("PACT_BROKER_URL") is { Length: > 0 } broker
            ? vérificateur.WithPactBrokerSource(new Uri(broker), options => options
                .ConsumerVersionSelectors(
                    new ConsumerVersionSelector { MainBranch = true },
                    new ConsumerVersionSelector { DeployedOrReleased = true })
                .PublishResults(Environment.GetEnvironmentVariable("VERSION")
                                ?? throw new InvalidOperationException("La variable VERSION est absente")))
            : vérificateur.WithDirectorySource(new DirectoryInfo("../../../../../contrats"));
}

/// <summary>Pact n'est pas écrit en .NET : il lui faut une vraie adresse, le serveur en mémoire ne suffit pas</summary>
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

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.AddTransient<IStartupFilter, SituationsDeDépart>());
    }
}

/// <summary>Met la base dans la situation demandée par le contrat. N'existe que dans les tests</summary>
public class SituationsDeDépart(NpgsqlDataSource dataSource, IPartieDeChasseRepository repository) : IStartupFilter
{
    public const string Chemin = "/situations";

    private record Situation(string State, Dictionary<string, string>? Params);

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> suite)
        => app =>
        {
            app.Map(Chemin, situations => situations.Run(async context =>
                await Préparer((await context.Request.ReadFromJsonAsync<Situation>())!)));
            suite(app);
        };

    private async Task Préparer(Situation situation)
    {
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

        if (status is null)
        {
            return;
        }

        var id = situation.Params?.GetValueOrDefault("id") is { } demandé ? Guid.Parse(demandé) : Guid.NewGuid();
        await repository.Save(new PartieDeChasse(
            id,
            new Terrain("Pitibon sur Sauldre") { NbGalinettes = 4 },
            [new Chasseur("Dédé") { BallesRestantes = 20 }],
            [new Event(new DateTime(2024, 4, 25, 9, 0, 0), "La partie de chasse commence")])
        {
            Status = status.Value
        });
    }
}
