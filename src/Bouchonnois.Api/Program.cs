using Bouchonnois.Api;
using Bouchonnois.Repository;
using Bouchonnois.Service;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.RespectNullableAnnotations = true;
    options.SerializerOptions.RespectRequiredConstructorParameters = true;
});
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RefusMétierHandler>();

builder.Services.AddSingleton(services => NpgsqlDataSource.Create(
    services.GetRequiredService<IConfiguration>().GetConnectionString("Bouchonnois")
    ?? throw new InvalidOperationException("La chaîne de connexion 'Bouchonnois' est absente")));
builder.Services.AddSingleton<PostgresPartieDeChasseRepository>();
builder.Services.AddSingleton<IPartieDeChasseRepository>(s => s.GetRequiredService<PostgresPartieDeChasseRepository>());
builder.Services.AddSingleton<Func<DateTime>>(() => DateTime.Now);
builder.Services.AddScoped<PartieDeChasseService>();
builder.Services.AddScoped<ConsulterLesParties>();

var app = builder.Build();

await app.Services.GetRequiredService<PostgresPartieDeChasseRepository>().CréerLeSchéma();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapOpenApi();
app.MapGet("/health", () => "ok").ExcludeFromDescription();
app.MapParties();

await app.RunAsync();
