using Bouchonnois.Domain;
using Npgsql;
using NpgsqlTypes;

namespace Bouchonnois.Repository
{
    public class PostgresPartieDeChasseRepository : IPartieDeChasseRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public PostgresPartieDeChasseRepository(NpgsqlDataSource dataSource) => _dataSource = dataSource;

        public async Task CréerLeSchéma()
        {
            await using var schema = typeof(PostgresPartieDeChasseRepository).Assembly
                .GetManifestResourceStream("schema.sql")!;
            using var reader = new StreamReader(schema);

            await using var command = _dataSource.CreateCommand(await reader.ReadToEndAsync());
            await command.ExecuteNonQueryAsync();
        }

        public async Task Save(PartieDeChasse partieDeChasse)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();
            await using var transaction = await connection.BeginTransactionAsync();
            await using var batch = new NpgsqlBatch(connection, transaction);

            batch.BatchCommands.Add(Command(
                """
                INSERT INTO parties (id, terrain, nb_galinettes, status) VALUES ($1, $2, $3, $4)
                ON CONFLICT (id) DO UPDATE SET terrain = $2, nb_galinettes = $3, status = $4
                """,
                partieDeChasse.Id,
                partieDeChasse.Terrain.Nom,
                partieDeChasse.Terrain.NbGalinettes,
                partieDeChasse.Status.ToString())
            );
            batch.BatchCommands.Add(Command("DELETE FROM chasseurs WHERE partie_id = $1", partieDeChasse.Id));
            batch.BatchCommands.Add(Command("DELETE FROM events WHERE partie_id = $1", partieDeChasse.Id));

            for (var ordre = 0; ordre < partieDeChasse.Chasseurs.Count; ordre++)
            {
                var chasseur = partieDeChasse.Chasseurs[ordre];
                batch.BatchCommands.Add(Command(
                    "INSERT INTO chasseurs (partie_id, ordre, nom, balles_restantes, nb_galinettes) VALUES ($1, $2, $3, $4, $5)",
                    partieDeChasse.Id, ordre, chasseur.Nom, chasseur.BallesRestantes, chasseur.NbGalinettes)
                );
            }

            for (var ordre = 0; ordre < partieDeChasse.Events.Count; ordre++)
            {
                var @event = partieDeChasse.Events[ordre];
                var insert = Command(
                    "INSERT INTO events (partie_id, ordre, message, date) VALUES ($1, $2, $3, $4)",
                    partieDeChasse.Id, ordre, @event.Message
                );
                insert.Parameters.Add(new NpgsqlParameter
                {
                    Value = DateTime.SpecifyKind(@event.Date, DateTimeKind.Unspecified),
                    NpgsqlDbType = NpgsqlDbType.Timestamp
                });
                batch.BatchCommands.Add(insert);
            }

            await batch.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
        }

        public async Task<PartieDeChasse> GetById(Guid partieDeChasseId)
        {
            await using var connection = await _dataSource.OpenConnectionAsync();
            await using var batch = new NpgsqlBatch(connection);

            batch.BatchCommands.Add(Command(
                "SELECT terrain, nb_galinettes, status FROM parties WHERE id = $1", partieDeChasseId));
            batch.BatchCommands.Add(Command(
                "SELECT nom, balles_restantes, nb_galinettes FROM chasseurs WHERE partie_id = $1 ORDER BY ordre", partieDeChasseId));
            batch.BatchCommands.Add(Command(
                "SELECT date, message FROM events WHERE partie_id = $1 ORDER BY ordre", partieDeChasseId));

            await using var reader = await batch.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
            {
                return null!;
            }

            var terrain = new Terrain(reader.GetString(0)) { NbGalinettes = reader.GetInt32(1) };
            var status = Enum.Parse<PartieStatus>(reader.GetString(2));

            await reader.NextResultAsync();
            var chasseurs = new List<Chasseur>();
            while (await reader.ReadAsync())
            {
                chasseurs.Add(new Chasseur(reader.GetString(0))
                {
                    BallesRestantes = reader.GetInt32(1),
                    NbGalinettes = reader.GetInt32(2)
                });
            }

            await reader.NextResultAsync();
            var events = new List<Event>();
            while (await reader.ReadAsync())
            {
                events.Add(new Event(reader.GetDateTime(0), reader.GetString(1)));
            }

            return new PartieDeChasse(partieDeChasseId, terrain, chasseurs, events) { Status = status };
        }

        private static NpgsqlBatchCommand Command(string sql, params object[] parameters)
        {
            var command = new NpgsqlBatchCommand(sql);
            foreach (var parameter in parameters)
            {
                command.Parameters.Add(new NpgsqlParameter { Value = parameter });
            }

            return command;
        }
    }
}
