using System.Net;
using NFluent;
using PactNet;
using PactNet.Matchers;
using Xunit;

namespace Alerte.Tests;

/// <summary>
/// Ce que l'alerte attend de l'API du Bouchonnois, et rien de plus.
/// Produit `src/contrats/Alerte-Bouchonnois.json`, que l'API vérifie de son côté.
/// </summary>
public class ContratAvecLeBouchonnoisTests
{
    private readonly IPactBuilderV4 _contrat = Pact
        .V4("Alerte", "Bouchonnois", new PactConfig { PactDir = "../../../../../contrats" })
        .WithHttpInteractions();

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
            .WithJsonBody(Match.MinType(
                new
                {
                    // N'importe quel nom convient, mais le statut doit être exactement celui-là
                    terrain = Match.Type("Pitibon sur Sauldre"),
                    status = Match.Equality(status)
                }, 1));

        await _contrat.VerifyAsync(async bouchonnois =>
        {
            var parties = await new ClientDuBouchonnois(new HttpClient { BaseAddress = bouchonnois.MockServerUri }).Parties();

            Check.That(Bulletin.Pour(parties).Niveau).IsEqualTo(niveau);
        });
    }
}
