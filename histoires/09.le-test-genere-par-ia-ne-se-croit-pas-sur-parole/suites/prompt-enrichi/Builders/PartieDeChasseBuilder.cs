using Bouchonnois.Domain;

namespace Bouchonnois.Tests.Builders;

/// <summary>Par défaut : une partie en cours, 3 galinettes, Dédé et Bernard avec 5 balles chacun.</summary>
public class PartieDeChasseBuilder
{
    private readonly List<ChasseurBuilder> _chasseurs = [];
    private int _galinettes = 3;
    private PartieStatus _status = PartieStatus.EnCours;

    public static PartieDeChasseBuilder UnePartieDeChasse() => new();

    public PartieDeChasseBuilder Avec(params ChasseurBuilder[] chasseurs)
    {
        _chasseurs.AddRange(chasseurs);
        return this;
    }

    public PartieDeChasseBuilder AvecDesGalinettes(int galinettes)
    {
        _galinettes = galinettes;
        return this;
    }

    public PartieDeChasseBuilder SansGalinette() => AvecDesGalinettes(0);

    public PartieDeChasseBuilder AuStatus(PartieStatus status)
    {
        _status = status;
        return this;
    }

    public PartieDeChasseBuilder PendantLApéro() => AuStatus(PartieStatus.Apéro);

    public PartieDeChasseBuilder Terminée() => AuStatus(PartieStatus.Terminée);

    public PartieDeChasse Build()
    {
        var chasseurs = _chasseurs.Count > 0
            ? _chasseurs
            : [ChasseurBuilder.UnChasseur("Dédé"), ChasseurBuilder.UnChasseur("Bernard")];

        return new PartieDeChasse(
            Guid.NewGuid(),
            new Terrain("Pitibon sur Sauldre") { NbGalinettes = _galinettes },
            chasseurs.Select(c => c.Build()).ToList())
        {
            Status = _status
        };
    }
}
