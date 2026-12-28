using ArchUnitNET.Domain;

namespace Bouchonnois.ArchitectureTests;

public class RèglesDeDépendance
{
    private static readonly IObjectProvider<IType> LeDomaine = Dans(@"^Bouchonnois\.Domain", "Le domaine");
    private static readonly IObjectProvider<IType> LesServices = Dans(@"^Bouchonnois\.Service", "Les services");
    private static readonly IObjectProvider<IType> LApi = Dans(@"^Bouchonnois\.Api", "L'API");

    private static readonly IObjectProvider<IType> LInfrastructure =
        Dans(@"^Bouchonnois\.(Repository|Queries|Tables)", "L'infrastructure");

    private static readonly IObjectProvider<IType> LAccèsAuxDonnées =
        Dans(@"^(Dapper|Npgsql)", "Dapper et Npgsql");

    [Fact]
    public void LeDomaineNeDépendDeRien()
        => Types().That().Are(LeDomaine).Should()
            .NotDependOnAny(LesServices).AndShould()
            .NotDependOnAny(LInfrastructure).AndShould()
            .NotDependOnAny(LApi)
            .Vérifier();

    [Fact]
    public void LesServicesNeConnaissentNiLInfrastructureNiLApi()
        => Types().That().Are(LesServices).Should()
            .NotDependOnAny(LInfrastructure).AndShould()
            .NotDependOnAny(LApi)
            .Vérifier();

    [Fact]
    public void UnRepositoryImplémenteLePortDuDomaine()
        => Classes().That()
            .ResideInNamespaceMatching(@"^Bouchonnois\.Repository$").Should()
            .ImplementInterface(typeof(IPartieDeChasseRepository))
            .Vérifier();

    [Fact]
    public void LApiNAccèdePasAuxDonnéesElleMême()
        => Types().That().Are(LApi).Should()
            .NotDependOnAny(LAccèsAuxDonnées)
            .Vérifier();

    private static IObjectProvider<IType> Dans(string namespaces, string nom)
        => Types().That().ResideInNamespaceMatching(namespaces).As(nom);
}
