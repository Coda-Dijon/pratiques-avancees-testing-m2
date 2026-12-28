using Bouchonnois.Domain;
using Bouchonnois.Domain.Exceptions;
using NFluent;
using Xunit;

namespace Bouchonnois.Tests.Service;

public class TirerTest : PartieDeChasseServiceTest
{
    [Fact]
    public async Task Consomme_une_balle_du_chasseur_qui_tire()
    {
        var partie = UnePartie();

        await Service.Tirer(partie.Id, Bernard);

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(7);
        Check.That(ChasseurDe(partie, Bernard).NbGalinettes).IsEqualTo(0);
        Check.That(ChasseurDe(partie, Dédé).BallesRestantes).IsEqualTo(20);
        Check.That(partie.Terrain.NbGalinettes).IsEqualTo(3);
        CheckSauvegardéeAvec(partie, "Bernard tire");
    }

    [Fact]
    public async Task Permet_de_tirer_sa_dernière_balle()
    {
        var partie = UnePartie(ballesDeBernard: 1);

        await Service.Tirer(partie.Id, Bernard);

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(0);
        CheckSauvegardéeAvec(partie, "Bernard tire");
    }

    [Fact]
    public async Task Permet_de_tirer_quand_il_n_y_a_plus_de_galinettes()
    {
        var partie = UnePartie(galinettes: 0);

        await Service.Tirer(partie.Id, Bernard);

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(7);
        CheckSauvegardéeAvec(partie, "Bernard tire");
    }

    [Fact]
    public void Échoue_quand_la_partie_n_existe_pas()
    {
        Check.ThatCode(() => Service.Tirer(Guid.NewGuid(), Bernard))
            .Throws<LaPartieDeChasseNexistePas>();

        Check.That(Repository.PartiesSauvegardées).IsEmpty();
    }

    [Fact]
    public void Échoue_quand_le_chasseur_est_inconnu()
    {
        var partie = UnePartie();

        Check.ThatCode(() => Service.Tirer(partie.Id, "Robert"))
            .Throws<ChasseurInconnu>()
            .WithMessage("Chasseur inconnu Robert");

        CheckRienNeSEstPassé(partie);
    }

    [Fact]
    public void Échoue_quand_le_chasseur_n_a_plus_de_balles()
    {
        var partie = UnePartie(ballesDeBernard: 0);

        Check.ThatCode(() => Service.Tirer(partie.Id, Bernard))
            .Throws<TasPlusDeBallesMonVieuxChasseALaMain>();

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(0);
        CheckSauvegardéeAvec(partie, "Bernard tire -> T'as plus de balles mon vieux, chasse à la main");
    }

    [Fact]
    public void Échoue_pendant_l_apéro()
    {
        var partie = UnePartie(PartieStatus.Apéro);

        Check.ThatCode(() => Service.Tirer(partie.Id, Bernard))
            .Throws<OnTirePasPendantLapéroCestSacré>();

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(8);
        CheckSauvegardéeAvec(partie, "Bernard veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!");
    }

    [Fact]
    public void Échoue_quand_la_partie_est_terminée()
    {
        var partie = UnePartie(PartieStatus.Terminée);

        Check.ThatCode(() => Service.Tirer(partie.Id, Bernard))
            .Throws<OnTirePasQuandLaPartieEstTerminée>();

        Check.That(ChasseurDe(partie, Bernard).BallesRestantes).IsEqualTo(8);
        CheckSauvegardéeAvec(partie, "Bernard veut tirer -> On tire pas quand la partie est terminée");
    }
}
