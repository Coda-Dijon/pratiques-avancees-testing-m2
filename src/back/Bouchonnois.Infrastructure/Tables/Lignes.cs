namespace Bouchonnois.Tables
{
    public class LignePartie
    {
        public Guid Id { get; set; }
        public string Terrain { get; set; } = "";
        public int NbGalinettes { get; set; }
        public string Status { get; set; } = "";
        public List<LigneChasseur> Chasseurs { get; set; } = [];
        public List<LigneEvent> Events { get; set; } = [];
    }

    public class LigneChasseur
    {
        public Guid PartieId { get; set; }
        public int Ordre { get; set; }
        public string Nom { get; set; } = "";
        public int BallesRestantes { get; set; }
        public int NbGalinettes { get; set; }
    }

    public class LigneEvent
    {
        public Guid PartieId { get; set; }
        public int Ordre { get; set; }
        public DateTime Date { get; set; }
        public string Message { get; set; } = "";
    }
}
