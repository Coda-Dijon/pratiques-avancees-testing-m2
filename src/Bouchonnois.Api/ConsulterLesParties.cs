using Npgsql;

namespace Bouchonnois.Api;

public class ConsulterLesParties(NpgsqlDataSource dataSource)
{
    public async Task<List<RésuméDePartie>> Toutes()
    {
        await using var command = dataSource.CreateCommand(
            """
            SELECT p.id, p.terrain, p.nb_galinettes, p.status,
                   (SELECT count(*)::int FROM chasseurs c WHERE c.partie_id = p.id)
            FROM parties p
            ORDER BY (SELECT min(e.date) FROM events e WHERE e.partie_id = p.id) DESC, p.id
            """);
        await using var reader = await command.ExecuteReaderAsync();

        var parties = new List<RésuméDePartie>();
        while (await reader.ReadAsync())
        {
            parties.Add(new RésuméDePartie(
                reader.GetGuid(0), reader.GetString(1), reader.GetInt32(2), reader.GetString(3), reader.GetInt32(4)));
        }

        return parties;
    }
}
