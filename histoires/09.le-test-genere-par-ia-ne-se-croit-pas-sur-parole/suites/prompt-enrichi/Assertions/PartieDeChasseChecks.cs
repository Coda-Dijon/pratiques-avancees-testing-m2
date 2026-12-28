using Bouchonnois.Domain;
using NFluent;
using NFluent.Extensibility;
using NFluent.Kernel;

namespace Bouchonnois.Tests.Assertions;

public static class PartieDeChasseChecks
{
    private record Tableau(string Nom, int Balles, int Galinettes);

    /// <summary>Le tireur a une balle de moins. Ni les autres chasseurs ni le terrain ne bougent.</summary>
    public static ICheckLink<ICheck<PartieDeChasse>> ADépenséUneBalle(
        this ICheck<PartieDeChasse> check, PartieDeChasse avant, string tireur)
        => check.EstDansLÉtat(
            Tableaux(avant, tireur, balles: -1, galinettes: 0),
            avant.Terrain.NbGalinettes,
            $"{tireur} devait seulement dépenser une balle");

    /// <summary>Une balle de moins et une galinette de plus au tireur, une galinette de moins sur le terrain.</summary>
    public static ICheckLink<ICheck<PartieDeChasse>> APrisUneGalinette(
        this ICheck<PartieDeChasse> check, PartieDeChasse avant, string tireur)
        => check.EstDansLÉtat(
            Tableaux(avant, tireur, balles: -1, galinettes: 1),
            avant.Terrain.NbGalinettes - 1,
            $"{tireur} devait prendre une galinette du terrain avec une balle");

    /// <summary>Ni les balles, ni les galinettes n'ont bougé.</summary>
    public static ICheckLink<ICheck<PartieDeChasse>> NAChangéNiBallesNiGalinettes(
        this ICheck<PartieDeChasse> check, PartieDeChasse avant)
        => check.EstDansLÉtat(
            Tableaux(avant, tireur: null, balles: 0, galinettes: 0),
            avant.Terrain.NbGalinettes,
            "les balles et les galinettes ne devaient pas bouger");

    /// <summary>Un seul événement s'est ajouté à ceux d'avant, celui attendu.</summary>
    public static ICheckLink<ICheck<PartieDeChasse>> ANoté(
        this ICheck<PartieDeChasse> check, PartieDeChasse avant, DateTime date, string message)
    {
        var attendus = avant.Events.Append(new Event(date, message)).ToList();

        ExtensibilityHelper.BeginCheck(check)
            .FailWhen(
                partie => !partie.Events.SequenceEqual(attendus),
                $"L'événement attendu \"{message}\" n'a pas été noté (ou pas seul) dans la {{0}}.")
            .OnNegate("L'événement ne devait pas être noté dans la {0}.")
            .EndCheck();

        return ExtensibilityHelper.BuildCheckLink(check);
    }

    private static List<Tableau> Tableaux(PartieDeChasse partie, string? tireur, int balles, int galinettes)
        => partie.Chasseurs
            .Select(c => c.Nom == tireur
                ? new Tableau(c.Nom, c.BallesRestantes + balles, c.NbGalinettes + galinettes)
                : new Tableau(c.Nom, c.BallesRestantes, c.NbGalinettes))
            .ToList();

    private static ICheckLink<ICheck<PartieDeChasse>> EstDansLÉtat(
        this ICheck<PartieDeChasse> check, List<Tableau> chasseurs, int galinettesSurLeTerrain, string attente)
    {
        var attendu = Décrire(chasseurs, galinettesSurLeTerrain);

        ExtensibilityHelper.BeginCheck(check)
            .FailWhen(
                partie => Décrire(partie) != attendu,
                $"Dans la {{0}}, {attente}.\nAttendu : {attendu}")
            .OnNegate("La {0} ne devait pas être dans cet état.")
            .EndCheck();

        return ExtensibilityHelper.BuildCheckLink(check);
    }

    private static string Décrire(PartieDeChasse partie)
        => Décrire(Tableaux(partie, tireur: null, balles: 0, galinettes: 0), partie.Terrain.NbGalinettes);

    private static string Décrire(List<Tableau> chasseurs, int galinettesSurLeTerrain)
        => $"terrain: {galinettesSurLeTerrain} galinette(s) ; " +
           string.Join(" ; ", chasseurs.Select(c => $"{c.Nom}: {c.Balles} balle(s), {c.Galinettes} galinette(s)"));
}
