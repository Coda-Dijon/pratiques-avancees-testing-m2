using Bouchonnois.Domain.Exceptions;
using Bouchonnois.Tests.Assertions;
using NFluent;
using static Bouchonnois.Tests.Builders.ChasseurBuilder;
using static Bouchonnois.Tests.Builders.PartieDeChasseBuilder;

namespace Bouchonnois.Tests.Service;

public class TirerSurUneGalinetteTests : PartieDeChasseServiceTest
{
    // Règles : un tir retire une balle au tireur ; toucher une galinette la fait passer du terrain au chasseur

    [Fact]
    public async Task Toucher_une_galinette_la_retire_du_terrain_et_la_donne_au_tireur_contre_une_balle()
    {
        var avant = await Étant(UnePartieDeChasse()
            .Avec(UnChasseur("Dédé"), UnChasseur("Bernard").AyantPris(2), UnChasseur("Robert")));

        await Service.TirerSurUneGalinette(avant.Id, "Bernard");

        Check.That(await Enregistrée(avant.Id)).APrisUneGalinette(avant, "Bernard");
    }

    [Fact]
    public async Task La_dernière_galinette_du_terrain_peut_être_touchée_avec_la_dernière_balle()
    {
        var avant = await Étant(UnePartieDeChasse()
            .AvecDesGalinettes(1)
            .Avec(UnChasseur("Dédé").AvecDesBalles(1)));

        await Service.TirerSurUneGalinette(avant.Id, "Dédé");

        Check.That(await Enregistrée(avant.Id)).APrisUneGalinette(avant, "Dédé");
    }

    [Fact]
    public async Task Une_galinette_touchée_est_notée_dans_les_événements()
    {
        var avant = await Étant(UnePartieDeChasse());

        await Service.TirerSurUneGalinette(avant.Id, "Dédé");

        Check.That(await Enregistrée(avant.Id)).ANoté(avant, Maintenant, "Dédé tire sur une galinette");
    }

    // Règle : sans balle, on ne tire pas

    [Fact]
    public async Task Sans_balle_on_ne_tire_pas_sur_une_galinette()
    {
        var avant = await Étant(UnePartieDeChasse().Avec(UnChasseur("Dédé").SansBalle()));

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");

        await Assert.ThrowsAsync<TasPlusDeBallesMonVieuxChasseALaMain>(tir);
        Check.That(await Enregistrée(avant.Id))
            .NAChangéNiBallesNiGalinettes(avant)
            .And.ANoté(avant, Maintenant,
                "Dédé veut tirer sur une galinette -> T'as plus de balles mon vieux, chasse à la main");
    }

    // Règle : sans galinette sur le terrain, on n'en touche pas

    [Fact]
    public async Task Sans_galinette_sur_le_terrain_on_n_en_touche_pas()
    {
        var avant = await Étant(UnePartieDeChasse().SansGalinette());

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");

        await Assert.ThrowsAsync<TasTropPicoléMonVieuxTasRienTouché>(tir);
        Check.That(await Enregistrée(avant.Id)).NAChangéNiBallesNiGalinettes(avant);
    }

    // Règle : pendant l'apéro ou une fois la partie terminée, tout tir est refusé et noté

    [Fact]
    public async Task Pendant_l_apéro_on_ne_tire_pas_sur_une_galinette_et_la_tentative_est_notée()
    {
        var avant = await Étant(UnePartieDeChasse().PendantLApéro());

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");

        await Assert.ThrowsAsync<OnTirePasPendantLapéroCestSacré>(tir);
        Check.That(await Enregistrée(avant.Id))
            .NAChangéNiBallesNiGalinettes(avant)
            .And.ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!");
    }

    [Fact]
    public async Task Une_fois_la_partie_terminée_on_ne_tire_pas_sur_une_galinette_et_la_tentative_est_notée()
    {
        var avant = await Étant(UnePartieDeChasse().Terminée());

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");

        await Assert.ThrowsAsync<OnTirePasQuandLaPartieEstTerminée>(tir);
        Check.That(await Enregistrée(avant.Id))
            .NAChangéNiBallesNiGalinettes(avant)
            .And.ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas quand la partie est terminée");
    }

    [Fact]
    public async Task Pendant_l_apéro_un_tir_sur_un_terrain_sans_galinette_est_refusé_à_cause_de_l_apéro_et_noté()
    {
        var avant = await Étant(UnePartieDeChasse().PendantLApéro().SansGalinette());

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");

        await Assert.ThrowsAsync<OnTirePasPendantLapéroCestSacré>(tir);
        Check.That(await Enregistrée(avant.Id))
            .ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!");
    }

    [Fact]
    public async Task Partie_terminée_un_tir_sur_un_terrain_sans_galinette_est_refusé_pour_cette_raison_et_noté()
    {
        var avant = await Étant(UnePartieDeChasse().Terminée().SansGalinette());

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Dédé");

        await Assert.ThrowsAsync<OnTirePasQuandLaPartieEstTerminée>(tir);
        Check.That(await Enregistrée(avant.Id))
            .ANoté(avant, Maintenant, "Dédé veut tirer -> On tire pas quand la partie est terminée");
    }

    // Refus qui ne découlent pas des règles énoncées : comportement actuel

    [Fact]
    public async Task Un_inconnu_ne_tire_pas_sur_une_galinette()
    {
        var avant = await Étant(UnePartieDeChasse());

        var tir = () => Service.TirerSurUneGalinette(avant.Id, "Michel");

        var refus = await Assert.ThrowsAsync<ChasseurInconnu>(tir);
        Check.That(refus.Message).IsEqualTo("Chasseur inconnu Michel");
        Check.That(await Enregistrée(avant.Id)).NAChangéNiBallesNiGalinettes(avant);
    }

    [Fact]
    public async Task On_ne_tire_pas_sur_une_galinette_dans_une_partie_qui_n_existe_pas()
    {
        var tir = () => Service.TirerSurUneGalinette(Guid.NewGuid(), "Dédé");

        await Assert.ThrowsAsync<LaPartieDeChasseNexistePas>(tir);
    }
}
