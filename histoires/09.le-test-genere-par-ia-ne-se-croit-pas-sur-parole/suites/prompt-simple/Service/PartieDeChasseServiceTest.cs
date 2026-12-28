using Bouchonnois.Domain;
using Bouchonnois.Repository;
using Bouchonnois.Service;
using NFluent;

namespace Bouchonnois.Tests.Service;

public abstract class PartieDeChasseServiceTest
{
    protected const string Dédé = "Dédé";
    protected const string Bernard = "Bernard";

    private static readonly DateTime Maintenant = new(2024, 6, 1, 10, 30, 0);

    protected readonly PartieDeChasseRepositoryEnMémoire Repository = new();
    protected readonly PartieDeChasseService Service;

    protected PartieDeChasseServiceTest()
        => Service = new PartieDeChasseService(Repository, () => Maintenant);

    // Bernard est volontairement en second, pour vérifier que c'est bien lui qui tire
    protected PartieDeChasse UnePartie(
        PartieStatus status = PartieStatus.EnCours,
        int galinettes = 3,
        int ballesDeBernard = 8)
    {
        var partie = new PartieDeChasse(
            Guid.NewGuid(),
            new Terrain("Pitibon sur Sauldre") { NbGalinettes = galinettes },
            [
                new Chasseur(Dédé) { BallesRestantes = 20 },
                new Chasseur(Bernard) { BallesRestantes = ballesDeBernard }
            ],
            status);

        Repository.Ajouter(partie);

        return partie;
    }

    protected static Chasseur ChasseurDe(PartieDeChasse partie, string nom)
        => partie.Chasseurs.Single(c => c.Nom == nom);

    protected void CheckSauvegardéeAvec(PartieDeChasse partie, string message)
    {
        Check.That(Repository.PartiesSauvegardées).ContainsExactly(partie);
        Check.That(partie.Events).ContainsExactly(new Event(Maintenant, message));
    }

    protected void CheckRienNeSEstPassé(PartieDeChasse partie)
    {
        Check.That(Repository.PartiesSauvegardées).IsEmpty();
        Check.That(partie.Events).IsEmpty();
    }

    protected class PartieDeChasseRepositoryEnMémoire : IPartieDeChasseRepository
    {
        private readonly Dictionary<Guid, PartieDeChasse> _parties = new();
        private readonly List<PartieDeChasse> _partiesSauvegardées = [];

        public IReadOnlyList<PartieDeChasse> PartiesSauvegardées => _partiesSauvegardées;

        public void Ajouter(PartieDeChasse partie) => _parties.Add(partie.Id, partie);

        public Task Save(PartieDeChasse partieDeChasse)
        {
            _partiesSauvegardées.Add(partieDeChasse);
            return Task.CompletedTask;
        }

        public Task<PartieDeChasse> GetById(Guid partieDeChasseId)
            => Task.FromResult(_parties.GetValueOrDefault(partieDeChasseId)!);
    }
}
