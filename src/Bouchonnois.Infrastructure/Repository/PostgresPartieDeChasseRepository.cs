using Bouchonnois.Domain;
using Bouchonnois.Tables;
using Dapper;
using Npgsql;

namespace Bouchonnois.Repository
{
    public class PostgresPartieDeChasseRepository : IPartieDeChasseRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public PostgresPartieDeChasseRepository(NpgsqlDataSource dataSource) => _dataSource = dataSource;

        public async Task Save(PartieDeChasse partieDeChasse)
        {
            var partie = partieDeChasse.VersLesTables();

            await using var connection = await _dataSource.OpenConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();

            await connection.ExecuteAsync(
                """
                INSERT INTO parties (id, terrain, nb_galinettes, status)
                VALUES (@Id, @Terrain, @NbGalinettes, @Status)
                ON CONFLICT (id) DO UPDATE
                    SET terrain = @Terrain, nb_galinettes = @NbGalinettes, status = @Status;

                DELETE FROM chasseurs WHERE partie_id = @Id;
                DELETE FROM events WHERE partie_id = @Id;
                """,
                partie, transaction);

            await connection.ExecuteAsync(
                """
                INSERT INTO chasseurs (partie_id, ordre, nom, balles_restantes, nb_galinettes)
                VALUES (@PartieId, @Ordre, @Nom, @BallesRestantes, @NbGalinettes)
                """,
                partie.Chasseurs, transaction);

            await connection.ExecuteAsync(
                "INSERT INTO events (partie_id, ordre, date, message) VALUES (@PartieId, @Ordre, @Date, @Message)",
                partie.Events, transaction);

            await transaction.CommitAsync();
        }

        public async Task<PartieDeChasse> GetById(Guid partieDeChasseId)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();
            await using var résultats = await connection.QueryMultipleAsync(
                """
                SELECT * FROM parties WHERE id = @Id;
                SELECT * FROM chasseurs WHERE partie_id = @Id ORDER BY ordre;
                SELECT * FROM events WHERE partie_id = @Id ORDER BY ordre;
                """,
                new { Id = partieDeChasseId });

            var partie = await résultats.ReadSingleOrDefaultAsync<LignePartie>();

            if (partie == null)
            {
                return null!;
            }

            partie.Chasseurs = (await résultats.ReadAsync<LigneChasseur>()).AsList();
            partie.Events = (await résultats.ReadAsync<LigneEvent>()).AsList();

            return partie.VersLeDomaine();
        }
    }
}
