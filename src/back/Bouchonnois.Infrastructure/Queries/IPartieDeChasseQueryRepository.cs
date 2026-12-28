namespace Bouchonnois.Queries
{
    public interface IPartieDeChasseQueryRepository
    {
        Task<IReadOnlyList<RésuméDePartie>> Toutes();
    }

    public record RésuméDePartie(
        Guid Id,
        string Terrain,
        int NbGalinettes,
        string Status,
        int NbChasseurs,
        DateTime Debut,
        DateTime DernierEvenement);
}
