using Bouchonnois.Domain;
using Bouchonnois.Repository;
using Microsoft.AspNetCore.SignalR;

namespace Bouchonnois.Api.Journal;

/// <summary>Diffuse le journal aux abonnés après chaque sauvegarde, sans que le métier le sache</summary>
public class RepositoryAvecDiffusionDuJournal(
    IPartieDeChasseRepository repository,
    IHubContext<JournalHub, IAbonnéAuJournal> hub) : IPartieDeChasseRepository
{
    public async Task Save(PartieDeChasse partieDeChasse)
    {
        await repository.Save(partieDeChasse);

        await hub.Clients
            .Group(partieDeChasse.Id.ToString())
            .JournalMisAJour(Événement.ToJournal(partieDeChasse));
    }

    public Task<PartieDeChasse> GetById(Guid partieDeChasseId) => repository.GetById(partieDeChasseId);
}
