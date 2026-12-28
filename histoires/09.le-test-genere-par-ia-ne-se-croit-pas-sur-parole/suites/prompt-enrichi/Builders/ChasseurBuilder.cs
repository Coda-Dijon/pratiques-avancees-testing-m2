using Bouchonnois.Domain;

namespace Bouchonnois.Tests.Builders;

public class ChasseurBuilder
{
    private readonly string _nom;
    private int _balles = 5;
    private int _galinettes;

    private ChasseurBuilder(string nom) => _nom = nom;

    public static ChasseurBuilder UnChasseur(string nom) => new(nom);

    public ChasseurBuilder AvecDesBalles(int balles)
    {
        _balles = balles;
        return this;
    }

    public ChasseurBuilder SansBalle() => AvecDesBalles(0);

    public ChasseurBuilder AyantPris(int galinettes)
    {
        _galinettes = galinettes;
        return this;
    }

    public Chasseur Build() => new(_nom) { BallesRestantes = _balles, NbGalinettes = _galinettes };
}
