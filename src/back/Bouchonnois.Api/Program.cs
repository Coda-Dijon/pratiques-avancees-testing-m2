using Bouchonnois;
using Bouchonnois.Api;
using Bouchonnois.Api.Journal;
using Bouchonnois.Domain;
using Bouchonnois.Repository;
using Bouchonnois.Service;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.RespectNullableAnnotations = true;
    options.SerializerOptions.Converters.Add(new TexteSansCaractèreNul());
    options.SerializerOptions.RespectRequiredConstructorParameters = true;
});
builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<RefusMétierHandler>();

builder.Services.AddPersistance(services =>
    services.GetRequiredService<IConfiguration>().GetConnectionString("Bouchonnois")
    ?? throw new InvalidOperationException("La chaîne de connexion 'Bouchonnois' est absente"));
builder.Services.AddSignalR();
builder.Services.AddSingleton<IPartieDeChasseRepository>(services =>
    ActivatorUtilities.CreateInstance<RepositoryAvecDiffusionDuJournal>(
        services, services.GetRequiredService<PostgresPartieDeChasseRepository>()));
builder.Services.AddSingleton<Func<DateTime>>(() => DateTime.Now);
builder.Services.AddScoped<PartieDeChasseService>();

var app = builder.Build();

await app.Services.CréerLeSchéma();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapOpenApi();
app.MapScalarApiReference(options => options.WithTitle("API du Bouchonnois"));
app.MapGet("/health", () => "ok").ExcludeFromDescription();
app.MapParties();
app.MapHub<JournalHub>("/hubs/journal");

await app.RunAsync();
