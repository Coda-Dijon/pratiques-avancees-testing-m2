using Bouchonnois.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using static Microsoft.AspNetCore.Http.StatusCodes;

namespace Bouchonnois.Api;

public class RefusMétierHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken _)
    {
        if (Traduire(exception) is not var (status, message))
        {
            return false;
        }

        context.Response.StatusCode = status;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = { Status = status, Title = exception.GetType().Name, Detail = message }
        });
    }

    private static (int Status, string Message)? Traduire(Exception exception)
        => exception switch
        {
            LaPartieDeChasseNexistePas => (Status404NotFound, "Cette partie de chasse n'existe pas"),
            ImpossibleDeDémarrerUnePartieSansGalinettes => (Status400BadRequest, "Impossible de démarrer une partie sans galinettes"),
            ImpossibleDeDémarrerUnePartieSansChasseur => (Status400BadRequest, "Impossible de démarrer une partie sans chasseur"),
            ImpossibleDeDémarrerUnePartieAvecUnChasseurSansBalle => (Status400BadRequest, "Impossible de démarrer une partie avec un chasseur sans balle"),
            ImpossibleDeDémarrerUnePartieAvecDesHomonymes => (Status400BadRequest, "Impossible de démarrer une partie avec deux chasseurs du même nom"),
            ImpossibleDeRejoindreUnePartieSansBalle => (Status400BadRequest, "Impossible de rejoindre une partie sans balle"),
            ChasseurInconnu => (Status400BadRequest, exception.Message),
            TasPlusDeBallesMonVieuxChasseALaMain => (Status409Conflict, "T'as plus de balles mon vieux, chasse à la main"),
            TasTropPicoléMonVieuxTasRienTouché => (Status409Conflict, "T'as trop picolé mon vieux, t'as rien touché"),
            OnTirePasPendantLapéroCestSacré => (Status409Conflict, "On tire pas pendant l'apéro, c'est sacré !!!"),
            OnTirePasQuandLaPartieEstTerminée => (Status409Conflict, "On tire pas quand la partie est terminée"),
            OnEstDéjàEnTrainDePrendreLapéro => (Status409Conflict, "On est déjà en train de prendre l'apéro"),
            OnPrendPasLapéroQuandLaPartieEstTerminée => (Status409Conflict, "On prend pas l'apéro quand la partie est terminée"),
            LaChasseEstDéjàEnCours => (Status409Conflict, "La chasse est déjà en cours"),
            CeChasseurEstDéjàDansLaPartie => (Status409Conflict, exception.Message),
            OnRejointPasUnePartiePendantLapéro => (Status409Conflict, "On rejoint pas une partie pendant l'apéro"),
            QuandCestFiniCestFini => (Status409Conflict, "Quand c'est fini, c'est fini"),
            _ => null
        };
}
