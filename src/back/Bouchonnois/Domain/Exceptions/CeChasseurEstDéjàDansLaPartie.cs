namespace Bouchonnois.Domain.Exceptions
{
    public class CeChasseurEstDéjàDansLaPartie : Exception
    {
        public CeChasseurEstDéjàDansLaPartie(string chasseur)
            : base($"{chasseur} est déjà dans la partie")
        {
        }
    }
}
