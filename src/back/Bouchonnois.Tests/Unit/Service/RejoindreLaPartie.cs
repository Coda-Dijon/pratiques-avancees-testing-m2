namespace Bouchonnois.Tests.Unit.Service;

public class RejoindreLaPartie : PartieDeChasseServiceTest
{
    private const string Raymond = "Raymond";

    [Fact]
    public async Task QuandLaPartieEstEnCours()
    {
        var partieDeChasse = AvecUnePartieDeChasseExistante(
            UnePartieDeChasseDuBouchonnois()
                .SurUnTerrainRicheEnGalinettes()
                .Avec(Dédé(), Bernard())
        );

        await PartieDeChasseService.RejoindreLaPartie(partieDeChasse.Id, Raymond, 6);

        Repository.SavedPartieDeChasse()!
            .ContientLeChasseurAvec(Raymond, ballesRestantes: 6, galinettes: 0)
            .ContientLeChasseurAvec(Chasseurs.Dédé, ballesRestantes: 20, galinettes: 0)
            .ContientLeChasseurAvec(Chasseurs.Bernard, ballesRestantes: 8, galinettes: 0)
            .AÉmisLÉvénement(Now, "Raymond rejoint la partie avec 6 balles");
    }

    [Fact]
    public async Task AvecUneSeuleBalle()
    {
        var partieDeChasse = AvecUnePartieDeChasseExistante(UnePartieDeChasseDuBouchonnois().Avec(Dédé()));

        await PartieDeChasseService.RejoindreLaPartie(partieDeChasse.Id, Raymond, 1);

        Repository.SavedPartieDeChasse()!.ContientLeChasseurAvec(Raymond, ballesRestantes: 1, galinettes: 0);
    }

    [Fact]
    public void EchoueCarPartieNexistePas()
        => Refuse<LaPartieDeChasseNexistePas>(Guid.NewGuid(), Raymond, 6);

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void EchoueSansBalle(int nbBalles)
        => Refuse<ImpossibleDeRejoindreUnePartieSansBalle>(UnePartieDeChasseDuBouchonnois(), Raymond, nbBalles);

    [Fact]
    public void EchoueSiLeChasseurEstDéjàDansLaPartie()
    {
        var partieDeChasse = AvecUnePartieDeChasseExistante(
            UnePartieDeChasseDuBouchonnois().Avec(Dédé(), Bernard()));

        Check.ThatCode(() => PartieDeChasseService.RejoindreLaPartie(partieDeChasse.Id, Chasseurs.Bernard, 6))
            .Throws<CeChasseurEstDéjàDansLaPartie>()
            .WithMessage("Bernard est déjà dans la partie");
        Check.That(Repository.SavedPartieDeChasse()).IsNull();
    }

    [Fact]
    public void EchoueSiLesChasseursSontEnApero()
        => Refuse<OnRejointPasUnePartiePendantLapéro>(UnePartieDeChasseDuBouchonnois().EnPleinApéro(), Raymond, 6);

    [Fact]
    public void EchoueSiLaPartieDeChasseEstTerminée()
        => Refuse<QuandCestFiniCestFini>(UnePartieDeChasseDuBouchonnois().Terminée(), Raymond, 6);

    private void Refuse<TException>(PartieDeChasseBuilder partie, string nom, int nbBalles) where TException : Exception
        => Refuse<TException>(AvecUnePartieDeChasseExistante(partie.Avec(Dédé())).Id, nom, nbBalles);

    private void Refuse<TException>(Guid id, string nom, int nbBalles) where TException : Exception
    {
        Check.ThatCode(() => PartieDeChasseService.RejoindreLaPartie(id, nom, nbBalles)).Throws<TException>();
        Check.That(Repository.SavedPartieDeChasse()).IsNull();
    }
}
