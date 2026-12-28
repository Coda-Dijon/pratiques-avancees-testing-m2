using Bouchonnois.Domain;

namespace Bouchonnois.Api;

public record DémarrerUnePartie(TerrainDeChasse Terrain, List<ChasseurArmé> Chasseurs);

public record TerrainDeChasse(string Nom, int NbGalinettes);

public record ChasseurArmé(string Nom, int NbBalles);

public record TirDuChasseur(string Chasseur);

public record PartieDémarrée(Guid Id);

public record PartieFinie(string Vainqueur);

public record RésuméDePartie(Guid Id, string Terrain, int NbGalinettes, string Status, int NbChasseurs);

public record DétailDePartie(Guid Id, TerrainDeChasse Terrain, string Status, List<ÉtatDuChasseur> Chasseurs)
{
    public static DétailDePartie Depuis(PartieDeChasse partie)
        => new(
            partie.Id,
            new TerrainDeChasse(partie.Terrain.Nom, partie.Terrain.NbGalinettes),
            partie.Status.ToString(),
            partie.Chasseurs.Select(c => new ÉtatDuChasseur(c.Nom, c.BallesRestantes, c.NbGalinettes)).ToList()
        );
}

public record ÉtatDuChasseur(string Nom, int BallesRestantes, int NbGalinettes);
