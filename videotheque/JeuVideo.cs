using System.Security.Principal;

namespace videotheque;

public class JeuVideo(string titre, int annee, int dureeLocation, string description, string plateforme, int agePegi)
    : Media(titre, annee, dureeLocation, description)
{
    public string Plateforme { get; set; } = plateforme;
    public int AgePegi { get; set; } = agePegi;
    
}