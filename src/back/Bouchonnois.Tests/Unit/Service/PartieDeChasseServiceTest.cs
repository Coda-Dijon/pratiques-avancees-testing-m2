namespace Bouchonnois.Tests.Unit.Service;

public abstract class PartieDeChasseServiceTest
{
    protected static readonly DateTime Now = new(2024, 6, 6, 14, 50, 45, DateTimeKind.Utc);
    private static readonly Func<DateTime> TimeProvider = () => Now;

    protected readonly PartieDeChasseRepositoryForTests Repository;
    protected readonly PartieDeChasseService PartieDeChasseService;

    protected PartieDeChasseServiceTest()
    {
        Repository = new PartieDeChasseRepositoryForTests();
        PartieDeChasseService = new PartieDeChasseService(Repository, TimeProvider);
    }

    protected PartieDeChasse AvecUnePartieDeChasseExistante(PartieDeChasseBuilder builder)
    {
        var partieDeChasse = builder.Build();
        Repository.Add(partieDeChasse);

        return partieDeChasse;
    }

    // Pour les propriétés sur les cas d'échec : `action` lève bien `TException` et rien n'est sauvegardé
    protected async Task<bool> EchoueAvec<TException>(Func<Task> action) where TException : Exception
    {
        try
        {
            await action();
            return false;
        }
        catch (TException)
        {
            return Repository.SavedPartieDeChasse() is null;
        }
    }
}
