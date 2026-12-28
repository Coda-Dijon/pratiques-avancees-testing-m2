namespace Bouchonnois.Domain
{
    public interface IPartieDeChasseRepository
    {
        Task Save(PartieDeChasse partieDeChasse);
        Task<PartieDeChasse> GetById(Guid partieDeChasseId);
    }
}