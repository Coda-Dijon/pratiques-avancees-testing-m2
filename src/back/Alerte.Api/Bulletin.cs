namespace Alerte;

public record PartieDeChasse(string Terrain, string Status);

public record Bulletin(string Niveau, string Conseil, IReadOnlyList<string> Terrains)
{
    public static Bulletin Pour(IReadOnlyCollection<PartieDeChasse> parties)
    {
        if (TerrainsEn(parties, "EnCours") is { Count: > 0 } enCours)
        {
            return new Bulletin("Danger", "Restez chez vous : ça tire sur tout ce qui bouge", enCours);
        }

        if (TerrainsEn(parties, "Apéro") is { Count: > 0 } àLApéro)
        {
            return new Bulletin("Prudence", "Les chasseurs sont à l'apéro : sortez vite, et rentrez avant la reprise", àLApéro);
        }

        return new Bulletin("Tranquille", "Aucune chasse en cours : vous pouvez sortir sans danger", []);
    }

    private static List<string> TerrainsEn(IEnumerable<PartieDeChasse> parties, string status)
        => parties.Where(p => p.Status == status).Select(p => p.Terrain).Distinct().ToList();
}
