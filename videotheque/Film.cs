using System.Security.Principal;

namespace videotheque;

public class Film(string titre, int annee, int dureeLocation, string description, int duree)
    : Media(titre, annee, dureeLocation, description)
{
    public int Duree { get; set; } = duree;

    public override string ToString()
    {
        return $"""
            {base.ToString()}
            Durée du film: {Duree} min
            """;
    }
}