using Alerte;
using NFluent;
using Xunit;

namespace Alerte.Tests;

public class BulletinTests
{
    [Fact]
    public void DangerQuandUneChasseEstEnCours()
    {
        var bulletin = Bulletin.Pour([
            new PartieDeChasse("Pitibon sur Sauldre", "Apéro"),
            new PartieDeChasse("Le Bouchonnois", "EnCours")
        ]);

        Check.That(bulletin.Niveau).IsEqualTo("Danger");
        Check.That(bulletin.Conseil).IsEqualTo("Restez chez vous : ça tire sur tout ce qui bouge");
        Check.That(bulletin.Terrains).ContainsExactly("Le Bouchonnois");
    }

    [Fact]
    public void PrudenceQuandTousLesChasseursSontÀLApéro()
    {
        var bulletin = Bulletin.Pour([
            new PartieDeChasse("Pitibon sur Sauldre", "Apéro"),
            new PartieDeChasse("Le Bouchonnois", "Terminée")
        ]);

        Check.That(bulletin.Niveau).IsEqualTo("Prudence");
        Check.That(bulletin.Conseil).IsEqualTo("Les chasseurs sont à l'apéro : sortez vite, et rentrez avant la reprise");
        Check.That(bulletin.Terrains).ContainsExactly("Pitibon sur Sauldre");
    }

    [Fact]
    public void TranquilleQuandToutesLesPartiesSontTerminées()
    {
        var bulletin = Bulletin.Pour([new PartieDeChasse("Pitibon sur Sauldre", "Terminée")]);

        Check.That(bulletin.Niveau).IsEqualTo("Tranquille");
        Check.That(bulletin.Conseil).IsEqualTo("Aucune chasse en cours : vous pouvez sortir sans danger");
        Check.That(bulletin.Terrains).IsEmpty();
    }

    [Fact]
    public void TranquilleSansAucunePartie()
    {
        var bulletin = Bulletin.Pour([]);

        Check.That(bulletin.Niveau).IsEqualTo("Tranquille");
        Check.That(bulletin.Conseil).IsEqualTo("Aucune chasse en cours : vous pouvez sortir sans danger");
        Check.That(bulletin.Terrains).IsEmpty();
    }
}
