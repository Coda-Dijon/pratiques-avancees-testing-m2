using Bouchonnois.Domain;
using Bouchonnois.Service;
using Bouchonnois.Tests.Builders;
using Bouchonnois.Tests.Doubles;

namespace Bouchonnois.Tests.Service;

public abstract class PartieDeChasseServiceTest
{
    protected static readonly DateTime Maintenant = new(2024, 4, 25, 9, 0, 0);

    private readonly FakePartieDeChasseRepository _repository = new();

    protected PartieDeChasseServiceTest()
        => Service = new PartieDeChasseService(_repository, () => Maintenant);

    protected PartieDeChasseService Service { get; }

    /// <summary>Enregistre la partie et rend la photo de ce qui est persisté avant d'agir.</summary>
    protected async Task<PartieDeChasse> Étant(PartieDeChasseBuilder builder)
    {
        var partie = builder.Build();
        await _repository.Save(partie);

        return await Enregistrée(partie.Id);
    }

    protected Task<PartieDeChasse> Enregistrée(Guid id) => _repository.GetById(id);
}
