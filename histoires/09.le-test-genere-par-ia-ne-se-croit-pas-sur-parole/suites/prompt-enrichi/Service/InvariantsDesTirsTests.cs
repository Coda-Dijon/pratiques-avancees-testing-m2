using Bouchonnois.Domain;
using Bouchonnois.Domain.Exceptions;
using Bouchonnois.Service;
using Bouchonnois.Tests.Assertions;
using Bouchonnois.Tests.Builders;
using Bouchonnois.Tests.Doubles;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using NFluent;
using Check = NFluent.Check;

namespace Bouchonnois.Tests.Service;

public class InvariantsDesTirsTests
{
    public enum Visée
    {
        AuHasard,
        SurUneGalinette
    }

    public record Tir(Visée Visée, string Tireur);

    public record Scénario(PartieStatus Status, int Galinettes, (string Nom, int Balles)[] Chasseurs, Tir[] Tirs)
    {
        public override string ToString()
            => $"{Status}, {Galinettes} galinette(s), " +
               $"chasseurs [{string.Join(", ", Chasseurs.Select(c => $"{c.Nom}: {c.Balles} balle(s)"))}], " +
               $"tirs [{string.Join(", ", Tirs.Select(t => $"{t.Tireur} {t.Visée}"))}]";
    }

    private static readonly string[] Noms = ["Dédé", "Bernard", "Robert"];

    // Peu de balles et de galinettes : on veut souvent tomber sur les stocks vides
    private static Arbitrary<Scénario> Scénarios(params PartieStatus[] status)
    {
        var tir =
            from visée in Gen.Elements(Visée.AuHasard, Visée.SurUneGalinette)
            from tireur in Gen.Elements(Noms.Append("Michel").ToArray())
            select new Tir(visée, tireur);

        var scénario =
            from unStatus in Gen.Elements(status)
            from galinettes in Gen.Choose(0, 3)
            from nbChasseurs in Gen.Choose(1, Noms.Length)
            from balles in Gen.Choose(0, 3).ArrayOf(nbChasseurs)
            from tirs in tir.NonEmptyListOf()
            select new Scénario(unStatus, galinettes, Noms.Zip(balles).ToArray(), tirs.ToArray());

        return Arb.From(scénario);
    }

    private static Arbitrary<Scénario> ToutesLesParties()
        => Scénarios(PartieStatus.EnCours, PartieStatus.Apéro, PartieStatus.Terminée);

    [Property]
    public Property Un_refus_ne_change_ni_les_balles_ni_les_galinettes()
        => Prop.ForAll(ToutesLesParties(), scénario => Jouer(scénario, (avant, après, _, refus) =>
        {
            if (refus is not null)
            {
                Check.That(après).NAChangéNiBallesNiGalinettes(avant);
            }
        }));

    [Property]
    public Property Un_tir_accepté_ne_coûte_qu_une_balle_au_seul_tireur()
        => Prop.ForAll(ToutesLesParties(), scénario => Jouer(scénario, (avant, après, tir, refus) =>
        {
            if (refus is null && tir.Visée == Visée.AuHasard)
            {
                Check.That(après).ADépenséUneBalle(avant, tir.Tireur);
            }
            else if (refus is null)
            {
                Check.That(après).APrisUneGalinette(avant, tir.Tireur);
            }
        }));

    [Property]
    public Property Aucune_galinette_ne_se_perd_ni_ne_se_crée()
        => Prop.ForAll(ToutesLesParties(), scénario => Jouer(scénario, (_, après, _, _) =>
            Check.That(après.Terrain.NbGalinettes + après.Chasseurs.Sum(c => c.NbGalinettes))
                .IsEqualTo(scénario.Galinettes)));

    [Property]
    public Property Les_balles_et_les_galinettes_du_terrain_ne_deviennent_jamais_négatives()
        => Prop.ForAll(ToutesLesParties(), scénario => Jouer(scénario, (_, après, _, _) =>
        {
            Check.That(après.Terrain.NbGalinettes).IsPositiveOrZero();
            Check.That(après.Chasseurs.All(c => c.BallesRestantes >= 0)).IsTrue();
        }));

    [Property]
    public Property Pendant_l_apéro_ou_partie_terminée_tout_tir_au_hasard_est_refusé_pour_cette_raison_et_noté()
        => ToutTirEstRefuséHorsChasse(Visée.AuHasard);

    [Property]
    public Property Pendant_l_apéro_ou_partie_terminée_tout_tir_sur_une_galinette_est_refusé_pour_cette_raison_et_noté()
        => ToutTirEstRefuséHorsChasse(Visée.SurUneGalinette);

    private static Property ToutTirEstRefuséHorsChasse(Visée visée)
        => Prop.ForAll(Scénarios(PartieStatus.Apéro, PartieStatus.Terminée), scénario =>
        {
            var tirs = scénario.Tirs.Select(t => t with { Visée = visée }).ToArray();

            Jouer(scénario with { Tirs = tirs }, (avant, après, _, refus) =>
            {
                Check.That(refus?.GetType()).IsEqualTo(
                    scénario.Status == PartieStatus.Apéro
                        ? typeof(OnTirePasPendantLapéroCestSacré)
                        : typeof(OnTirePasQuandLaPartieEstTerminée));
                Check.That(après.Events).HasSize(avant.Events.Count + 1);
            });
        });

    /// <summary>Joue les tirs un à un et vérifie, après chacun, l'état persisté.</summary>
    private static void Jouer(Scénario scénario, Action<PartieDeChasse, PartieDeChasse, Tir, Exception?> vérifier)
    {
        var repository = new FakePartieDeChasseRepository();
        var service = new PartieDeChasseService(repository, () => DateTime.UnixEpoch);

        var partie = PartieDeChasseBuilder.UnePartieDeChasse()
            .AuStatus(scénario.Status)
            .AvecDesGalinettes(scénario.Galinettes)
            .Avec(scénario.Chasseurs
                .Select(c => ChasseurBuilder.UnChasseur(c.Nom).AvecDesBalles(c.Balles))
                .ToArray())
            .Build();
        repository.Save(partie).GetAwaiter().GetResult();

        foreach (var tir in scénario.Tirs)
        {
            var avant = repository.GetById(partie.Id).GetAwaiter().GetResult();

            var refus = Record.Exception(() => (tir.Visée == Visée.AuHasard
                    ? service.Tirer(partie.Id, tir.Tireur)
                    : service.TirerSurUneGalinette(partie.Id, tir.Tireur))
                .GetAwaiter().GetResult());

            var après = repository.GetById(partie.Id).GetAwaiter().GetResult();
            vérifier(avant, après, tir, refus);
        }
    }
}
