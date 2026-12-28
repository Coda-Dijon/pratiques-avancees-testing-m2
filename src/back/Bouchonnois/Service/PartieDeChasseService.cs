using Bouchonnois.Domain;
using Bouchonnois.Domain.Exceptions;

namespace Bouchonnois.Service
{
    public class PartieDeChasseService
    {
        private readonly IPartieDeChasseRepository _repository;
        private readonly Func<DateTime> _timeProvider;

        public PartieDeChasseService(
            IPartieDeChasseRepository repository,
            Func<DateTime> timeProvider)
        {
            _repository = repository;
            _timeProvider = timeProvider;
        }

        public async Task<Guid> Demarrer((string nom, int nbGalinettes) terrainDeChasse, List<(string nom, int nbBalles)> chasseurs)
        {
            if (terrainDeChasse.nbGalinettes <= 0)
            {
                throw new ImpossibleDeDémarrerUnePartieSansGalinettes();
            }

            var partieDeChasse =
                new PartieDeChasse(Guid.NewGuid(),
                    new Terrain(terrainDeChasse.nom)
                    {
                        NbGalinettes = terrainDeChasse.nbGalinettes
                    }
                );

            foreach (var chasseur in chasseurs)
            {
                if (chasseur.nbBalles <= 0)
                {
                    throw new ImpossibleDeDémarrerUnePartieAvecUnChasseurSansBalle();
                }

                partieDeChasse.Chasseurs.Add(new Chasseur(chasseur.nom)
                {
                    BallesRestantes = chasseur.nbBalles
                });
            }

            if (partieDeChasse.Chasseurs.Count == 0)
            {
                throw new ImpossibleDeDémarrerUnePartieSansChasseur();
            }

            if (partieDeChasse.Chasseurs.DistinctBy(c => c.Nom).Count() != partieDeChasse.Chasseurs.Count)
            {
                throw new ImpossibleDeDémarrerUnePartieAvecDesHomonymes();
            }

            var chasseursToString = string.Join(
                ", ",
                partieDeChasse.Chasseurs.Select(c => c.Nom + $" ({c.BallesRestantes} balles)")
            );

            partieDeChasse.Events.Add(new Event(_timeProvider(),
                $"La partie de chasse commence à {partieDeChasse.Terrain.Nom} avec {chasseursToString}")
            );

            await _repository.Save(partieDeChasse);

            return partieDeChasse.Id;
        }

        public async Task RejoindreLaPartie(Guid id, string nom, int nbBalles)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            if (partieDeChasse.Status == PartieStatus.Apéro)
            {
                throw new OnRejointPasUnePartiePendantLapéro();
            }

            if (partieDeChasse.Status == PartieStatus.Terminée)
            {
                throw new QuandCestFiniCestFini();
            }

            if (nbBalles <= 0)
            {
                throw new ImpossibleDeRejoindreUnePartieSansBalle();
            }

            if (partieDeChasse.Chasseurs.Exists(c => c.Nom == nom))
            {
                throw new CeChasseurEstDéjàDansLaPartie(nom);
            }

            partieDeChasse.Chasseurs.Add(new Chasseur(nom) { BallesRestantes = nbBalles });
            partieDeChasse.Events.Add(new Event(_timeProvider(), $"{nom} rejoint la partie avec {nbBalles} balles"));

            await _repository.Save(partieDeChasse);
        }

        public async Task TirerSurUneGalinette(Guid id, string chasseur)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            await VérifierQueLaChasseEstEnCours(partieDeChasse, chasseur);

            if (partieDeChasse.Terrain.NbGalinettes == 0)
            {
                throw new TasTropPicoléMonVieuxTasRienTouché();
            }

            var chasseurQuiTire = await ChasseurQuiPeutTirer(partieDeChasse, chasseur, "veut tirer sur une galinette");

            chasseurQuiTire.BallesRestantes--;
            chasseurQuiTire.NbGalinettes++;
            partieDeChasse.Terrain.NbGalinettes--;
            partieDeChasse.Events.Add(new Event(_timeProvider(), $"{chasseur} tire sur une galinette"));

            await _repository.Save(partieDeChasse);
        }

        public async Task Tirer(Guid id, string chasseur)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            await VérifierQueLaChasseEstEnCours(partieDeChasse, chasseur);

            var chasseurQuiTire = await ChasseurQuiPeutTirer(partieDeChasse, chasseur, "tire");

            chasseurQuiTire.BallesRestantes--;
            partieDeChasse.Events.Add(new Event(_timeProvider(), $"{chasseur} tire"));

            await _repository.Save(partieDeChasse);
        }

        private async Task VérifierQueLaChasseEstEnCours(PartieDeChasse partieDeChasse, string nom)
        {
            if (partieDeChasse.Status == PartieStatus.Apéro)
            {
                throw await Refuser(partieDeChasse,
                    $"{nom} veut tirer -> On tire pas pendant l'apéro, c'est sacré !!!",
                    new OnTirePasPendantLapéroCestSacré());
            }

            if (partieDeChasse.Status == PartieStatus.Terminée)
            {
                throw await Refuser(partieDeChasse,
                    $"{nom} veut tirer -> On tire pas quand la partie est terminée",
                    new OnTirePasQuandLaPartieEstTerminée());
            }
        }

        private async Task<Chasseur> ChasseurQuiPeutTirer(PartieDeChasse partieDeChasse, string nom, string action)
        {
            var chasseur = partieDeChasse.Chasseurs.Find(c => c.Nom == nom) ?? throw new ChasseurInconnu(nom);

            if (chasseur.BallesRestantes == 0)
            {
                throw await Refuser(partieDeChasse,
                    $"{nom} {action} -> T'as plus de balles mon vieux, chasse à la main",
                    new TasPlusDeBallesMonVieuxChasseALaMain());
            }

            return chasseur;
        }

        // Un refus laisse une trace dans le journal
        private async Task<Exception> Refuser(PartieDeChasse partieDeChasse, string message, Exception refus)
        {
            partieDeChasse.Events.Add(new Event(_timeProvider(), message));
            await _repository.Save(partieDeChasse);

            return refus;
        }

        public async Task PrendreLapéro(Guid id)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            if (partieDeChasse.Status == PartieStatus.Apéro)
            {
                throw new OnEstDéjàEnTrainDePrendreLapéro();
            }
            else if (partieDeChasse.Status == PartieStatus.Terminée)
            {
                throw new OnPrendPasLapéroQuandLaPartieEstTerminée();
            }
            else
            {
                partieDeChasse.Status = PartieStatus.Apéro;
                partieDeChasse.Events.Add(new Event(_timeProvider(), "Petit apéro"));
                await _repository.Save(partieDeChasse);
            }
        }

        public async Task ReprendreLaPartie(Guid id)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            if (partieDeChasse.Status == PartieStatus.EnCours)
            {
                throw new LaChasseEstDéjàEnCours();
            }

            if (partieDeChasse.Status == PartieStatus.Terminée)
            {
                throw new QuandCestFiniCestFini();
            }

            partieDeChasse.Status = PartieStatus.EnCours;
            partieDeChasse.Events.Add(new Event(_timeProvider(), "Reprise de la chasse"));
            await _repository.Save(partieDeChasse);
        }

        public async Task<string> TerminerLaPartie(Guid id)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            var classement = partieDeChasse
                .Chasseurs
                .GroupBy(c => c.NbGalinettes)
                .OrderByDescending(g => g.Key);

            if (partieDeChasse.Status == PartieStatus.Terminée)
            {
                throw new QuandCestFiniCestFini();
            }

            partieDeChasse.Status = PartieStatus.Terminée;

            string result;

            if (classement.All(group => group.Key == 0))
            {
                result = "Brocouille";
                partieDeChasse.Events.Add(
                    new Event(_timeProvider(), "La partie de chasse est terminée, vainqueur : Brocouille")
                );
            }
            else
            {
                result = string.Join(", ", classement.ElementAt(0).Select(c => c.Nom));
                partieDeChasse.Events.Add(
                    new Event(_timeProvider(),
                        $"La partie de chasse est terminée, vainqueur : {string.Join(", ", classement.ElementAt(0).Select(c => $"{c.Nom} - {c.NbGalinettes} galinettes"))}"
                    )
                );
            }


            await _repository.Save(partieDeChasse);

            return result;
        }

        public async Task<string> ConsulterStatus(Guid id)
        {
            var partieDeChasse = await _repository.GetById(id);

            if (partieDeChasse == null)
            {
                throw new LaPartieDeChasseNexistePas();
            }

            return string.Join(
                Environment.NewLine,
                partieDeChasse.Events
                    .OrderByDescending(@event => @event.Date)
                    .Select(@event => @event.ToString())
            );
        }
    }
}