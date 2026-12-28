using Bouchonnois.Domain.Exceptions;
using Bouchonnois.Queries;
using Bouchonnois.Repository;
using Bouchonnois.Service;

namespace Bouchonnois.Api;

public static class PartiesEndpoints
{
    public static void MapParties(this IEndpointRouteBuilder app)
    {
        var parties = app.MapGroup("/parties").WithTags("Parties de chasse");

        parties.MapGet("/", (IPartieDeChasseQueryRepository repository) => repository.Toutes());

        parties.MapPost("/", async (DémarrerUnePartie demande, PartieDeChasseService service) =>
        {
            var id = await service.Demarrer(
                (demande.Terrain.Nom, demande.Terrain.NbGalinettes),
                demande.Chasseurs.Select(c => (c.Nom, c.NbBalles)).ToList()
            );

            return TypedResults.Created($"/parties/{id}", new PartieDémarrée(id));
        });

        parties.MapGet("/{id:guid}", async (Guid id, IPartieDeChasseRepository repository) =>
        {
            var partie = await repository.GetById(id) ?? throw new LaPartieDeChasseNexistePas();

            return DétailDePartie.Depuis(partie);
        });

        parties.MapGet("/{id:guid}/journal", async (Guid id, IPartieDeChasseRepository repository) =>
        {
            var partie = await repository.GetById(id) ?? throw new LaPartieDeChasseNexistePas();

            return Événement.ToJournal(partie);
        });

        parties.MapGet("/{id:guid}/status", (Guid id, PartieDeChasseService service) => service.ConsulterStatus(id));

        parties.MapPost("/{id:guid}/chasseurs", async (Guid id, ChasseurArmé chasseur, PartieDeChasseService service) =>
        {
            await service.RejoindreLaPartie(id, chasseur.Nom, chasseur.NbBalles);
            return TypedResults.NoContent();
        });

        parties.MapPost("/{id:guid}/tirer", async (Guid id, TirDuChasseur tir, PartieDeChasseService service) =>
        {
            await service.Tirer(id, tir.Chasseur);
            return TypedResults.NoContent();
        });

        parties.MapPost("/{id:guid}/tirer-sur-une-galinette", async (Guid id, TirDuChasseur tir, PartieDeChasseService service) =>
        {
            await service.TirerSurUneGalinette(id, tir.Chasseur);
            return TypedResults.NoContent();
        });

        parties.MapPost("/{id:guid}/apero", async (Guid id, PartieDeChasseService service) =>
        {
            await service.PrendreLapéro(id);
            return TypedResults.NoContent();
        });

        parties.MapPost("/{id:guid}/reprise", async (Guid id, PartieDeChasseService service) =>
        {
            await service.ReprendreLaPartie(id);
            return TypedResults.NoContent();
        });

        parties.MapPost("/{id:guid}/fin", async (Guid id, PartieDeChasseService service) =>
            new PartieFinie(await service.TerminerLaPartie(id)));
    }
}
