using Microsoft.AspNetCore.SignalR;

namespace Bouchonnois.Api.Journal;

public interface IAbonnéAuJournal
{
    Task JournalMisAJour(IReadOnlyList<Événement> journal);
}

public class JournalHub : Hub<IAbonnéAuJournal>
{
    public Task Suivre(Guid partieId) => Groups.AddToGroupAsync(Context.ConnectionId, partieId.ToString());
}
