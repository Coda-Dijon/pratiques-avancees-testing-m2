using Alerte;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddHttpClient<ClientDuBouchonnois>((services, http) =>
{
    http.BaseAddress = new Uri(
        services.GetRequiredService<IConfiguration>()["Bouchonnois:Url"]
        ?? throw new InvalidOperationException("L'adresse 'Bouchonnois:Url' est absente"));
    http.Timeout = TimeSpan.FromSeconds(5);
});

var app = builder.Build();

app.UseExceptionHandler();
app.MapOpenApi();
app.MapScalarApiReference(options => options.WithTitle("Alerte aux habitants"));
app.MapGet("/health", () => "ok").ExcludeFromDescription();

app.MapGet("/alertes", async Task<IResult> (ClientDuBouchonnois bouchonnois) =>
{
    try
    {
        return TypedResults.Ok(Bulletin.Pour(await bouchonnois.Parties()));
    }
    catch (Exception e) when (e is HttpRequestException or TaskCanceledException)
    {
        return TypedResults.Problem(
            "Impossible de savoir si une chasse est en cours : dans le doute, restez chez vous",
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).Produces<Bulletin>().ProducesProblem(StatusCodes.Status503ServiceUnavailable);

await app.RunAsync();
