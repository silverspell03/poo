using System.Text;

namespace videotheque;

public abstract class Media(string titre, int annee, int dureeLocation, string description)
{
    public string Titre { get; set; } = titre;
    public int Annee { get; set; } = annee;
    public int DureeLocation { get; set; } =  dureeLocation;
    public string Description { get; set;} =  description;
    
    public override string ToString()
    {
        return $"""
                Titre du média: {Titre}
                Durée de location: {DureeLocation}
                Année de sortie: {Annee}
                Description: {Description}
                """;
    }
}