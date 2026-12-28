using Bouchonnois.Domain;
using Bouchonnois.Repository;

namespace Bouchonnois.IntegrationTests;

[Collection(BouchonnoisCollection.Nom)]
public class PostgresPartieDeChasseRepositoryTests(BouchonnoisFixture bouchonnois)
{
    private readonly PostgresPartieDeChasseRepository _repository = bouchonnois.Repository;

    [Fact]
    public async Task RelitUnePartieSauvegardée()
    {
        var partie = UnePartie();

        await _repository.Save(partie);
        var relue = await _repository.GetById(partie.Id);

        Check.That(relue.Id).IsEqualTo(partie.Id);
        Check.That(relue.Status).IsEqualTo(PartieStatus.Apéro);
        Check.That(relue.Terrain).HasFieldsWithSameValues(partie.Terrain);
        Check.That(relue.Chasseurs).HasSize(2);
        Check.That(relue.Chasseurs[0]).HasFieldsWithSameValues(partie.Chasseurs[0]);
        Check.That(relue.Chasseurs[1]).HasFieldsWithSameValues(partie.Chasseurs[1]);
        Check.That(relue.Events).ContainsExactly(partie.Events);
    }

    [Fact]
    public async Task RemplaceLÉtatPrécédent()
    {
        var partie = UnePartie();
        await _repository.Save(partie);

        partie.Status = PartieStatus.EnCours;
        partie.Terrain.NbGalinettes = 1;
        partie.Chasseurs[0].BallesRestantes = 19;
        partie.Events.Add(new Event(new DateTime(2024, 4, 25, 11, 0, 0), "Reprise de la chasse"));
        await _repository.Save(partie);

        var relue = await _repository.GetById(partie.Id);
        Check.That(relue.Status).IsEqualTo(PartieStatus.EnCours);
        Check.That(relue.Terrain.NbGalinettes).IsEqualTo(1);
        Check.That(relue.Chasseurs.Select(c => c.BallesRestantes)).ContainsExactly(19, 8);
        Check.That(relue.Events).ContainsExactly(partie.Events);
    }

    [Fact]
    public async Task NeTrouvePasUnePartieInconnue()
        => Check.That(await _repository.GetById(Guid.NewGuid())).IsNull();

    private static PartieDeChasse UnePartie()
    {
        var date = new DateTime(2024, 4, 25, 9, 0, 0);

        return new PartieDeChasse(
            Guid.NewGuid(),
            new Terrain("Pitibon sur Sauldre") { NbGalinettes = 3 },
            [
                new Chasseur("Dédé") { BallesRestantes = 20, NbGalinettes = 1 },
                new Chasseur("Bernard") { BallesRestantes = 8 }
            ],
            // Même date : seul l'ordre d'insertion départage ces événements
            [new Event(date, "Dédé tire"), new Event(date, "Bernard tire"), new Event(date, "Petit apéro")]
        ) { Status = PartieStatus.Apéro };
    }
}
