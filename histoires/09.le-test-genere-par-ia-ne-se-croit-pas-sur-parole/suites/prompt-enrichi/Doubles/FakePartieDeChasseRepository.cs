using Bouchonnois.Domain;
using Bouchonnois.Repository;

namespace Bouchonnois.Tests.Doubles;

/// <summary>
/// Repository en mémoire. Il ne conserve et ne rend que des copies, comme une vraie persistance :
/// une modification qui n'est pas enregistrée par <see cref="Save"/> est perdue.
/// </summary>
public class FakePartieDeChasseRepository : IPartieDeChasseRepository
{
    private readonly Dictionary<Guid, PartieDeChasse> _parties = new();

    public Task Save(PartieDeChasse partieDeChasse)
    {
        _parties[partieDeChasse.Id] = Copier(partieDeChasse);
        return Task.CompletedTask;
    }

    public Task<PartieDeChasse> GetById(Guid partieDeChasseId)
        => Task.FromResult(
            _parties.TryGetValue(partieDeChasseId, out var partie)
                ? Copier(partie)
                : null!);

    private static PartieDeChasse Copier(PartieDeChasse partie)
        => new(
            partie.Id,
            new Terrain(partie.Terrain.Nom) { NbGalinettes = partie.Terrain.NbGalinettes },
            partie.Chasseurs
                .Select(c => new Chasseur(c.Nom)
                {
                    BallesRestantes = c.BallesRestantes,
                    NbGalinettes = c.NbGalinettes
                })
                .ToList(),
            partie.Events.ToList())
        {
            Status = partie.Status
        };
}
