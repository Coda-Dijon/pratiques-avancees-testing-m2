using Bouchonnois.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace Bouchonnois.IntegrationTests;

[CollectionDefinition(Nom)]
public class BouchonnoisCollection : ICollectionFixture<BouchonnoisFixture>
{
    public const string Nom = "Bouchonnois";
}

/// <summary>Une API et un vrai Postgres, démarrés une seule fois pour tous les tests</summary>
public class BouchonnoisFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18-alpine").Build();

    public DateTime Maintenant { get; set; } = new(2024, 4, 25, 9, 0, 0);

    public PostgresPartieDeChasseRepository Repository
        => Services.GetRequiredService<PostgresPartieDeChasseRepository>();

    public Task InitializeAsync() => _postgres.StartAsync();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Bouchonnois", _postgres.GetConnectionString());
        builder.ConfigureTestServices(services =>
            services.AddSingleton<Func<DateTime>>(() => Maintenant));
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        await _postgres.DisposeAsync();
    }
}
