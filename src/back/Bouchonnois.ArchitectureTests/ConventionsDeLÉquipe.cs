using ArchUnitNET.Domain;
using ArchUnitNET.Fluent.Syntax.Elements.Members.MethodMembers;

namespace Bouchonnois.ArchitectureTests;

public class ConventionsDeLÉquipe
{
    private static readonly IObjectProvider<IType> NosTypes =
        Types().That().ResideInNamespaceMatching(@"^Bouchonnois").As("Nos types");

    private static GivenMethodMembersThat LesMéthodes()
        => MethodMembers().That().AreDeclaredIn(NosTypes).And().AreNoConstructors().And();

    // En async, Task sans résultat est l'équivalent de void
    [Fact]
    public void UneMéthodeGetRenvoieQuelqueChose()
        => LesMéthodes().HaveNameMatching("^Get[A-Z]").Should()
            .NotHaveReturnType(typeof(void)).AndShould()
            .NotHaveReturnType(typeof(Task))
            .Vérifier();

    [Fact]
    public void UneInterfaceCommenceParI()
        => Interfaces().That().Are(NosTypes).Should()
            .HaveNameMatching("^I[A-Z]")
            .Because("c'est la convention en C#")
            .Vérifier();

    // Aucune méthode Is, Has ou Set aujourd'hui : on assume que la règle attende la première
    [Fact]
    public void UneMéthodeIsOuHasRenvoieUnBooléen()
        => LesMéthodes().HaveNameMatching("^(Is|Has)[A-Z]").Should()
            .HaveReturnType(typeof(bool))
            .WithoutRequiringPositiveResults()
            .Vérifier();

    [Fact]
    public void UneMéthodeSetNeRenvoieRien()
        => LesMéthodes().HaveNameMatching("^Set[A-Z]").Should()
            .HaveReturnType(typeof(void))
            .WithoutRequiringPositiveResults()
            .Vérifier();
}
