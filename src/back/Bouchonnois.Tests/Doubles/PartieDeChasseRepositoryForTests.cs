using Bouchonnois.Domain;
using Bouchonnois.Repository;

namespace Bouchonnois.Tests.Doubles
{
    public class PartieDeChasseRepositoryForTests : IPartieDeChasseRepository
    {
        private readonly IDictionary<Guid, PartieDeChasse> _partiesDeChasse = new Dictionary<Guid, PartieDeChasse>();
        private PartieDeChasse? _savedPartieDeChasse;

        public Task Save(PartieDeChasse partieDeChasse)
        {
            _savedPartieDeChasse = partieDeChasse;
            _partiesDeChasse[partieDeChasse.Id] = partieDeChasse;

            return Task.CompletedTask;
        }

        public Task<PartieDeChasse> GetById(Guid partieDeChasseId)
            => Task.FromResult((_partiesDeChasse.ContainsKey(partieDeChasseId)
                ? _partiesDeChasse[partieDeChasseId]
                : null)!);

        public void Add(PartieDeChasse partieDeChasse) => _partiesDeChasse[partieDeChasse.Id] = partieDeChasse;
        public PartieDeChasse? SavedPartieDeChasse() => _savedPartieDeChasse;
    }
}