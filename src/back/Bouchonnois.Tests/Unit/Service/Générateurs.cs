using FsCheck;
using FsCheck.Fluent;

namespace Bouchonnois.Tests.Unit.Service;

using Chasseur = (string nom, int nbBalles);
using Terrain = (string nom, int nbGalinettes);

public static class Générateurs
{
    private static readonly Gen<string> UnNom =
        ArbMap.Default.GeneratorFor<string>().Where(nom => !string.IsNullOrWhiteSpace(nom));

    public static readonly Gen<Chasseur> ChasseurArmé =
        from nom in UnNom
        from nbBalles in Gen.Choose(1, 1000)
        select (nom, nbBalles);

    // Tout ce qui n'est pas "au moins un". Tiré entre -1000 et 0, le 0 ne sortirait presque jamais :
    // on insiste sur la frontière, là où se cachent les bugs
    private static readonly Gen<int> AucunOuMoins =
        Gen.OneOf(Gen.Constant(0), Gen.Choose(-1000, -1));

    public static readonly Gen<Chasseur> ChasseurSansBalle =
        from nom in UnNom
        from nbBalles in AucunOuMoins
        select (nom, nbBalles);

    public static readonly Arbitrary<Terrain> TerrainRicheEnGalinettes = UnTerrain(Gen.Choose(1, 1000));
    public static readonly Arbitrary<Terrain> TerrainSansGalinettes = UnTerrain(AucunOuMoins);

    public static readonly Arbitrary<List<Chasseur>> GroupeDeChasseursArmés =
        (from nbChasseurs in Gen.Choose(1, 50)
            from chasseurs in Gen.ListOf(ChasseurArmé, nbChasseurs)
            select SansHomonymes(chasseurs)).ToArbitrary();

    public static readonly Arbitrary<List<Chasseur>> GroupeAvecDesHomonymes =
        (from chasseurs in Gen.ListOf(ChasseurArmé).Where(chasseurs => chasseurs.Count > 0)
            from chasseur in Gen.Elements<Chasseur>(chasseurs)
            from nbBalles in Gen.Choose(1, 1000)
            select chasseurs.Append((chasseur.nom, nbBalles)).ToList()).ToArbitrary();

    // Peu de balles et peu de prénoms : les cas intéressants sortent vite, et restent lisibles
    public static readonly Arbitrary<List<Chasseur>> PetitGroupeDeChasseursArmés =
        Arb.From(
            (from nom in Gen.Elements("Dédé", "Bernard", "Robert", "Raymond", "Léon")
                from nbBalles in Gen.Choose(1, 5)
                select (nom, nbBalles)).NonEmptyListOf().Select(SansHomonymes),
            SansUnDesChasseurs);

    public static readonly Arbitrary<List<Chasseur>> GroupeAvecUnChasseurSansBalle =
        (from armés in Gen.ListOf(ChasseurArmé)
            from sansBalle in ChasseurSansBalle
            select armés.Append(sansBalle).ToList()).ToArbitrary();

    private static List<Chasseur> SansHomonymes(List<Chasseur> chasseurs)
        => chasseurs.DistinctBy(chasseur => chasseur.nom).ToList();

    // Le shrinker : comment simplifier un groupe qui fait échouer une propriété
    private static IEnumerable<List<Chasseur>> SansUnDesChasseurs(List<Chasseur> chasseurs)
        => chasseurs.Count == 1
            ? []
            : chasseurs.Select((_, retiré) => chasseurs.Where((_, i) => i != retiré).ToList());

    private static Arbitrary<Terrain> UnTerrain(Gen<int> galinettes)
        => (from nom in UnNom
            from nbGalinettes in galinettes
            select (nom, nbGalinettes)).ToArbitrary();
}
