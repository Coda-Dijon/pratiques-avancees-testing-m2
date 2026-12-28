using Bouchonnois.Domain;
using Bouchonnois.Queries;
using Bouchonnois.Repository;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace Bouchonnois
{
    public static class Persistance
    {
        public static IServiceCollection AddPersistance(this IServiceCollection services, Func<IServiceProvider, string> connectionString)
        {
            // nb_galinettes (SQL) <-> NbGalinettes (C#)
            DefaultTypeMap.MatchNamesWithUnderscores = true;

            return services
                .AddSingleton(s => NpgsqlDataSource.Create(connectionString(s)))
                .AddSingleton<PostgresPartieDeChasseRepository>()
                .AddSingleton<IPartieDeChasseRepository>(s => s.GetRequiredService<PostgresPartieDeChasseRepository>())
                .AddSingleton<IPartieDeChasseQueryRepository, PostgresPartieDeChasseQueryRepository>();
        }

        public static async Task CréerLeSchéma(this IServiceProvider services)
        {
            await using var schema = typeof(Persistance).Assembly.GetManifestResourceStream("schema.sql")!;
            using var reader = new StreamReader(schema);
            await using var connection = await services.GetRequiredService<NpgsqlDataSource>().OpenConnectionAsync();

            await connection.ExecuteAsync(await reader.ReadToEndAsync());
        }
    }
}
