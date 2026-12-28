using FsCheck.Fluent;
using FsCheck.Xunit;
using static Bouchonnois.Tests.Unit.Service.Générateurs;

namespace Bouchonnois.Tests.Unit.Service;

public class DemarrerUnePartieDeChasse : PartieDeChasseServiceTest
{
    [Fact]
    public async Task AvecPlusieursChasseurs()
    {
        var command = DémarrerUnePartieDeChasse()
            .Avec((Chasseurs.Dédé, 20), (Chasseurs.Bernard, 8), (Chasseurs.Robert, 12))
            .SurUnTerrainRicheEnGalinettes(3);

        await PartieDeChasseService.Demarrer(command.Terrain, command.Chasseurs);

        await Verify(Repository.SavedPartieDeChasse())
            .DontScrubDateTimes();
    }

    [Property]
    public FsCheck.Property Sur1TerrainAvecGalinettesEtDesChasseursArmésLaPartieDémarre()
        => Prop.ForAll(TerrainRicheEnGalinettes, GroupeDeChasseursArmés, async (terrain, chasseurs) =>
        {
            var id = await PartieDeChasseService.Demarrer(terrain, chasseurs);

            return Repository.SavedPartieDeChasse()!.Id == id;
        });

    [Property]
    public FsCheck.Property ChaqueChasseurPeutTirerToutesSesBalles()
        => Prop.ForAll(TerrainRicheEnGalinettes, PetitGroupeDeChasseursArmés, async (terrain, chasseurs) =>
        {
            var id = await PartieDeChasseService.Demarrer(terrain, chasseurs);

            foreach (var (nom, nbBalles) in chasseurs)
            {
                for (var tir = 0; tir < nbBalles; tir++)
                {
                    await PartieDeChasseService.Tirer(id, nom);
                }
            }

            return Repository.SavedPartieDeChasse()!.Chasseurs.All(c => c.BallesRestantes == 0);
        });

    [Property]
    public FsCheck.Property SansChasseurLaPartieNeDémarrePas()
        => Prop.ForAll(TerrainRicheEnGalinettes, terrain =>
            EchoueAvec<ImpossibleDeDémarrerUnePartieSansChasseur>(
                () => PartieDeChasseService.Demarrer(terrain, [])));

    [Property]
    public FsCheck.Property SurUnTerrainSansGalinettesLaPartieNeDémarrePas()
        => Prop.ForAll(TerrainSansGalinettes, GroupeDeChasseursArmés, (terrain, chasseurs) =>
            EchoueAvec<ImpossibleDeDémarrerUnePartieSansGalinettes>(
                () => PartieDeChasseService.Demarrer(terrain, chasseurs)));

    [Property]
    public FsCheck.Property SiAuMoinsUnChasseurNaPasDeBalleLaPartieNeDémarrePas()
        => Prop.ForAll(TerrainRicheEnGalinettes, GroupeAvecUnChasseurSansBalle, (terrain, chasseurs) =>
            EchoueAvec<ImpossibleDeDémarrerUnePartieAvecUnChasseurSansBalle>(
                () => PartieDeChasseService.Demarrer(terrain, chasseurs)));

    [Property]
    public FsCheck.Property AvecDesHomonymesLaPartieNeDémarrePas()
        => Prop.ForAll(TerrainRicheEnGalinettes, GroupeAvecDesHomonymes, (terrain, chasseurs) =>
            EchoueAvec<ImpossibleDeDémarrerUnePartieAvecDesHomonymes>(
                () => PartieDeChasseService.Demarrer(terrain, chasseurs)));
}
