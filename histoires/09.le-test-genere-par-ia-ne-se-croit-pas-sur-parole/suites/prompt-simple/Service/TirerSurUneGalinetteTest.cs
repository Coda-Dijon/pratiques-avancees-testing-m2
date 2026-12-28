using Bouchonnois.Domain;
using Bouchonnois.Domain.Exceptions;
using NFluent;
using Xunit;

namespace Bouchonnois.Tests.Service;

public class TirerSurUneGalinetteTest : PartieDeChasseServiceTest
{
    [Fact]
    public async Task Consomme_une_balle_et_fait_passer_une_galinette_du_terrain_au_chasseur()
    {
        var partie = UnePartie();

        await Service.TirerSurUneGalinette(partie.Id, Bernard);

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(7);
        Check.That(ChasseurDe(partie, Bernard).NbGalinettes).IsEqualTo(1);
        Check.That(ChasseurDe(partie, Dédé).BallesRestantes).IsEqualTo(20);
        Check.That(ChasseurDe(partie, Dédé).NbGalinettes).IsEqualTo(0);
        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(2);
        CheckSauvegardéeAvec(partie, "Bernard tire sur une galinette");
    }

    [Fact]
    public async Task Permet_de_tirer_la_dernière_galinette_avec_sa_dernière_balle()
    {
        var partie = UnePartie(galinettes: 1, ballesDeBernard: 1);

        await Service.TirerSurUneGalinette(partie.Id, Bernard);

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(0);
        Check.That(ChasseurDe(partie, Bernard).NbGalinettes).IsEqualTo(1);
        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(0);
        CheckSauvegardéeAvec(partie, "Bernard tire sur une galinette");
    }

    [Fact]
    public void Échoue_quand_la_partie_n_existe_pas()
    {
        Check.ThatCode(() => Service.TirerSurUneGalinette(Guid.NewGuid(), Bernard))
            .Throws<LaPartieDeChasseNexistePas>();

        Check.That(Repository.PartiesSauvegardées).IsEmpty();
    }

    // Comportement actuel : les galinettes sont vérifiées avant le statut de la partie
    [Theory]
    [InlineData(PartieStatus.EnCours)]
    [InlineData(PartieStatus.Apéro)]
    [InlineData(PartieStatus.Terminée)]
    public void Échoue_quand_il_n_y_a_plus_de_galinettes(PartieStatus status)
    {
        var partie = UnePartie(status, galinettes: 0);

        Check.ThatCode(() => Service.TirerSurUneGalinette(partie.Id, Bernard))
            .Throws<TasTropPicoléMonVieuxTasRienTouché>();

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(8);
        Check.That(ChasseurDe(partie, Bernard).NbGalinettes).IsEqualTo(0);
        CheckRienNeSEstPassé(partie);
    }

    [Fact]
    public void Échoue_quand_le_chasseur_est_inconnu()
    {
        var partie = UnePartie();

        Check.ThatCode(() => Service.TirerSurUneGalinette(partie.Id, "Robert"))
            .Throws<ChasseurInconnu>()
            .WithMessage("Chasseur inconnu Robert");

        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(3);
        CheckRienNeSEstPassé(partie);
    }

    [Fact]
    public void Échoue_quand_le_chasseur_n_a_plus_de_balles()
    {
        var partie = UnePartie(ballesDeBernard: 0);

        Check.ThatCode(() => Service.TirerSurUneGalinette(partie.Id, Bernard))
            .Throws<TasPlusDeBallesMonVieuxChasseALaMain>();

        Check.That(ChasseurDe(partie, Bernard).NbGalinettes).IsEqualTo(0);
        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(3);
        CheckSauvegardéeAvec(partie,
            "Bernard veut tirer sur une galinette -> T'as plus de balles mon vieux, chasse à la main");
    }

    [Fact]
    public void Échoue_pendant_l_apéro()
    {
        var partie = UnePartie(PartieStatus.Apéro);

        Check.ThatCode(() => Service.TirerSurUneGalinette(partie.Id, Bernard))
            .Throws<OnTirePasPendantLapéroCestSacré>();

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(8);
        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(3);
        CheckSauvegardéeAvec(partie, "Bernard veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!");
    }

    [Fact]
    public void Échoue_quand_la_partie_est_terminée()
    {
        var partie = UnePartie(PartieStatus.Terminée);

        Check.ThatCode(() => Service.TirerSurUneGalinette(partie.Id, Bernard))
            .Throws<OnTirePasQuandLaPartieEstTerminée>();

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(8);
        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(3);
        CheckSauvegardéeAvec(partie, "Bernard veut tirer -> On tire pas quand la partie est terminée");
    }
}
