using System.Text;

namespace videotheque;

public class Videotheque(List<Media> medias)
{
    public List<Media> Medias { get; set; } = medias;

    public int CalculerDureeMoyenneLocationMedias()
    {
        if (Medias.Count == 0)
            return 0;
        return Medias.Sum(p => p.DureeLocation) /  Medias.Count;
    }
}