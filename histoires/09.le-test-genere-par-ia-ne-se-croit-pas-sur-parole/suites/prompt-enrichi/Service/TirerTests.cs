using Bouchonnois.Domain.Exceptions;
using Bouchonnois.Tests.Assertions;
using NFluent;
using static Bouchonnois.Tests.Builders.ChasseurBuilder;
using static Bouchonnois.Tests.Builders.PartieDeChasseBuilder;

namespace Bouchonnois.Tests.Service;

public class TirerTests : PartieDeChasseServiceTest
{
    // Règle : un tir retire une balle au tireur, et ne change rien pour les autres

    [Fact]
    public async Task Un_tir_retire_une_balle_au_chasseur_qui_tire_et_à_lui_seul()
    {
        var avant = await Étant(UnePartieDeChasse()
            .Avec(UnChasseur("Dédé"), UnChasseur("Bernard").AvecDesBalles(8), UnChasseur("Robert")));

        await Service.Tirer(avant.Id, "Bernard");

        Check.That(await Enregistrée(avant.Id)).ADépenséUneBalle(avant, "Bernard");
    }

    [Fact]
    public async Task Un_chasseur_peut_tirer_sa_dernière_balle()
    {
        var avant = await Étant(UnePartieDeChasse().Avec(UnChasseur("Dédé").AvecDesBalles(1)));

        await Service.Tirer(avant.Id, "Dédé");

        Check.That(await Enregistrée(avant.Id)).ADépenséUneBalle(avant, "Dédé");
    }

    [Fact]
    public async Task On_peut_tirer_même_quand_il_n_y_a_plus_de_galinette()
    {
        var avant = await Étant(UnePartieDeChasse().SansGalinette());

        await Service.Tirer(avant.Id, "Dédé");

        Check.That(await Enregistrée(avant.Id)).ADépenséUneBalle(avant, "Dédé");
    }

    [Fact]
    public async Task Un_tir_est_noté_dans_les_événements()
    {
        var avant = await Étant(UnePartieDeChasse());

        await Service.Tirer(avant.Id, "Dédé");

        Check.That(await Enregistrée(avant.Id)).ANoté(avant, Maintenant, "Dédé tire");
    }

    // Règle : sans balle, on ne tire pas

    [Fact]
    public async Task Sans_balle_on_ne_tire_pas()
    {
        var avant = await Étant(UnePartieDeChasse().Avec(UnChasseur("Dédé").SansBalle()));

        var tir = () => Service.Tirer(avant.Id, "Dédé");

        await Assert.ThrowsAsync<TasPlusDeBallesMonVieuxChasseALaMain>(tir);
        Check.That(await Enregistrée(avant.Id))
            .NAChangéNiBallesNiGalinettes(avant)
            .And.ANoté(avant, Maintenant, "Dédé tire -> T'as plus de balles mon vieux, chasse à la main");
    }

    // Règle : pendant l'apéro ou une fois la partie terminée, tout tir est refusé et noté

    [Fact]
    public async Task Pendant_l_apéro_on_ne_tire_pas_et_la_tentative_est_notée()
    {
        var avant = await Étant(UnePartieDeChasse().PendantLApéro());

        var tir = () => Service.Tirer(avant.Id, "Dédé");

        await Assert.ThrowsAsync<OnTirePasPendantLapéroCestSacré>(tir);
        Check.That(await Enregistrée(avant.Id))
            .NAChangéNiBallesNiGalinettes(avant)
            .And.ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!");
    }

    [Fact]
    public async Task Une_fois_la_partie_terminée_on_ne_tire_pas_et_la_tentative_est_notée()
    {
        var avant = await Étant(UnePartieDeChasse().Terminée());

        var tir = () => Service.Tirer(avant.Id, "Dédé");

        await Assert.ThrowsAsync<OnTirePasQuandLaPartieEstTerminée>(tir);
        Check.That(await Enregistrée(avant.Id))
            .NAChangéNiBallesNiGalinettes(avant)
            .And.ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas quand la partie est terminée");
    }

    // Refus qui ne découlent pas des règles énoncées : comportement actuel

    [Fact]
    public async Task Un_inconnu_ne_tire_pas()
    {
        var avant = await Étant(UnePartieDeChasse());

        var tir = () => Service.Tirer(avant.Id, "Michel");

        var refus = await Assert.ThrowsAsync<ChasseurInconnu>(tir);
        Check.That(refus.Message).IsEqualTo("Chasseur inconnu Michel");
        Check.That(await Enregistrée(avant.Id)).NAChangéNiBallesNiGalinettes(avant);
    }

    [Fact]
    public async Task On_ne_tire_pas_dans_une_partie_qui_n_existe_pas()
    {
        var tir = () => Service.Tirer(Guid.NewGuid(), "Dédé");

        await Assert.ThrowsAsync<LaPartieDeChasseNexistePas>(tir);
    }
}
