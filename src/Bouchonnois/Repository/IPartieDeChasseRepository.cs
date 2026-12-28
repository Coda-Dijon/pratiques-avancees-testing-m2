using Bouchonnois.Domain;

namespace Bouchonnois.Repository
{
    public interface IPartieDeChasseRepository
    {
        Task Save(PartieDeChasse partieDeChasse);
        Task<PartieDeChasse> GetById(Guid partieDeChasseId);
    }
}