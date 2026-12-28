using Dapper;
using Npgsql;

namespace Bouchonnois.Queries
{
    public class PostgresPartieDeChasseQueryRepository : IPartieDeChasseQueryRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public PostgresPartieDeChasseQueryRepository(NpgsqlDataSource dataSource) => _dataSource = dataSource;

        public async Task<IReadOnlyList<RésuméDePartie>> Toutes()
        {
            await using var connection = await _dataSource.OpenConnectionAsync();

            var parties = await connection.QueryAsync<RésuméDePartie>(
                """
                SELECT p.id, p.terrain, p.nb_galinettes, p.status,
                       (SELECT count(*)::int FROM chasseurs c WHERE c.partie_id = p.id) AS NbChasseurs,
                       min(e.date) AS Debut,
                       max(e.date) AS DernierEvenement
                FROM parties p
                JOIN events e ON e.partie_id = p.id
                GROUP BY p.id
                ORDER BY Debut DESC, p.id
                """);

            return parties.AsList();
        }
    }
}
