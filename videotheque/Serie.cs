using System.Security.Principal;

namespace videotheque;

public class Serie(string titre, int annee, int dureeLocation, string description, int nbrSaisons)
    : Media(titre, annee, dureeLocation, description)
{
    public int NbrSaisons { get; set; } = nbrSaisons;
    
}