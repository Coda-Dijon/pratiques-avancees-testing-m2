using ArchUnitNET.Domain;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;
using Bouchonnois.Service;
using Dapper;
using Npgsql;

namespace Bouchonnois.ArchitectureTests;

public static class LArchitecture
{
    /// <summary>Le code compilé du Bouchonnois : le métier, l'infrastructure et l'API</summary>
    public static readonly Architecture DuBouchonnois =
        new ArchLoader()
            .LoadAssemblies(
                typeof(PartieDeChasseService).Assembly,
                typeof(Persistance).Assembly,
                typeof(Program).Assembly,
                // Chargées pour pouvoir interdire d'en dépendre
                typeof(SqlMapper).Assembly,
                typeof(NpgsqlConnection).Assembly)
            .Build();

    public static void Vérifier(this IArchRule règle) => règle.Check(DuBouchonnois);
}
