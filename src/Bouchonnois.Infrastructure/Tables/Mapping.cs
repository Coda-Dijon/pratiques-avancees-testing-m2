using Bouchonnois.Domain;
using Mapster;

namespace Bouchonnois.Tables
{
    public static class Mapping
    {
        private static readonly TypeAdapterConfig Config = Configurer();

        public static LignePartie VersLesTables(this PartieDeChasse partieDeChasse)
            => partieDeChasse.Adapt<LignePartie>(Config);

        public static PartieDeChasse VersLeDomaine(this LignePartie partie)
            => partie.Adapt<PartieDeChasse>(Config);

        private static TypeAdapterConfig Configurer()
        {
            var config = new TypeAdapterConfig();

            config.NewConfig<PartieDeChasse, LignePartie>()
                .Map(ligne => ligne.Terrain, partie => partie.Terrain.Nom)
                .Map(ligne => ligne.NbGalinettes, partie => partie.Terrain.NbGalinettes)
                .AfterMapping(Numéroter);

            // Le schéma stocke l'heure affichée au Bouchonnois, sans fuseau horaire
            config.NewConfig<Event, LigneEvent>()
                .Map(ligne => ligne.Date, @event => DateTime.SpecifyKind(@event.Date, DateTimeKind.Unspecified));

            config.NewConfig<LigneChasseur, Chasseur>()
                .ConstructUsing(ligne => new Chasseur(ligne.Nom));

            config.NewConfig<LignePartie, Terrain>()
                .ConstructUsing(ligne => new Terrain(ligne.Terrain));

            config.NewConfig<LignePartie, PartieDeChasse>()
                .MapWith(ligne => new PartieDeChasse(
                    ligne.Id,
                    ligne.Adapt<Terrain>(config),
                    ligne.Chasseurs.Adapt<List<Chasseur>>(config),
                    ligne.Events.Adapt<List<Event>>(config)
                ) { Status = Enum.Parse<PartieStatus>(ligne.Status) });

            config.Compile();

            return config;
        }

        private static void Numéroter(PartieDeChasse _, LignePartie partie)
        {
            for (var ordre = 0; ordre < partie.Chasseurs.Count; ordre++)
            {
                partie.Chasseurs[ordre].PartieId = partie.Id;
                partie.Chasseurs[ordre].Ordre = ordre;
            }

            for (var ordre = 0; ordre < partie.Events.Count; ordre++)
            {
                partie.Events[ordre].PartieId = partie.Id;
                partie.Events[ordre].Ordre = ordre;
            }
        }
    }
}
