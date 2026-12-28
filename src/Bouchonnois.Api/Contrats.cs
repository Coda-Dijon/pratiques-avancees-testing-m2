using Bouchonnois.Domain;

namespace Bouchonnois.Api;

public record DémarrerUnePartie(TerrainDeChasse Terrain, List<ChasseurArmé> Chasseurs);

public record TerrainDeChasse(string Nom, int NbGalinettes);

public record ChasseurArmé(string Nom, int NbBalles);

public record TirDuChasseur(string Chasseur);

public record PartieDémarrée(Guid Id);

public record PartieFinie(string Vainqueur);

public record DétailDePartie(
    Guid Id,
    TerrainDeChasse Terrain,
    string Status,
    List<ÉtatDuChasseur> Chasseurs,
    DateTime Debut)
{
    public static DétailDePartie Depuis(PartieDeChasse partie)
        => new(
            partie.Id,
            new TerrainDeChasse(partie.Terrain.Nom, partie.Terrain.NbGalinettes),
            partie.Status.ToString(),
            partie.Chasseurs.Select(c => new ÉtatDuChasseur(c.Nom, c.BallesRestantes, c.NbGalinettes)).ToList(),
            partie.Events.Min(e => e.Date)
        );
}

public record Événement(DateTime Date, string Message)
{
    public static IReadOnlyList<Événement> ToJournal(PartieDeChasse partie)
        => partie.Events.Select(e => new Événement(e.Date, e.Message)).ToList();
}

public record ÉtatDuChasseur(string Nom, int BallesRestantes, int NbGalinettes);
