using System.Text.Json;
using Bouchonnois.Domain;
using Bouchonnois.Repository;
using Bouchonnois.Tables;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Check = NFluent.Check;

namespace Bouchonnois.IntegrationTests;

[Collection(BouchonnoisCollection.Nom)]
public class AllerRetourTests(BouchonnoisFixture bouchonnois)
{
    private readonly IPartieDeChasseRepository _repository = bouchonnois.Repository;

    [Property]
    public Property VersLesTablesPuisVersLeDomaineNePerdRien()
        => Prop.ForAll(UnePartie, partie => VérifierQueRienNeChange(partie, partie.VersLesTables().VersLeDomaine()));

    // Chaque cas fait un vrai aller-retour en base : on en génère moins
    [Property(MaxTest = 50)]
    public Property SauvegarderPuisRelireNePerdRien()
        => Prop.ForAll(UnePartie, async partie =>
        {
            await _repository.Save(partie);

            VérifierQueRienNeChange(partie, await _repository.GetById(partie.Id));
        });

    private static void VérifierQueRienNeChange(PartieDeChasse attendue, PartieDeChasse obtenue)
        => Check.That(JsonSerializer.Serialize(obtenue)).IsEqualTo(JsonSerializer.Serialize(attendue));

    // L'API refuse le caractère nul, que Postgres ne sait pas stocker
    private static readonly Gen<string> UnTexte =
        ArbMap.Default.GeneratorFor<NonNull<string>>().Select(s => s.Get.Replace("\0", ""));

    private static readonly Gen<Chasseur> UnChasseur =
        from nom in UnTexte
        from balles in Gen.Choose(0, 1000)
        from galinettes in Gen.Choose(0, 1000)
        select new Chasseur(nom) { BallesRestantes = balles, NbGalinettes = galinettes };

    // Postgres garde les microsecondes, .NET va jusqu'à 100 nanosecondes : cette perte est acceptée
    private static readonly Gen<DateTime> UneDate =
        from secondes in Gen.Choose(0, 366 * 24 * 60 * 60 - 1)
        from microsecondes in Gen.Choose(0, 999_999)
        select new DateTime(2024, 1, 1).AddSeconds(secondes).AddMicroseconds(microsecondes);

    private static readonly Gen<Event> UnEvent =
        from date in UneDate
        from message in UnTexte
        select new Event(date, message);

    private static readonly Arbitrary<PartieDeChasse> UnePartie =
        (from id in ArbMap.Default.GeneratorFor<Guid>()
            from terrain in UnTexte
            from nbGalinettes in Gen.Choose(0, 1000)
            from status in Gen.Elements(Enum.GetValues<PartieStatus>())
            from chasseurs in Gen.ListOf(UnChasseur)
            from events in Gen.ListOf(UnEvent)
            select new PartieDeChasse(id, new Terrain(terrain) { NbGalinettes = nbGalinettes }, chasseurs, events)
            {
                Status = status
            }).ToArbitrary();
}
