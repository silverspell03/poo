using System.Text;

namespace boutique;

public class Stock(List<Produit> produits)
{
    public string[] ArrayListeProduits => produits.Select(p => p.ToString()).ToArray();

    public decimal ValeurTotale() => produits.Sum(p => p.Prix);
    
    public string ListeProduits()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Liste produits:");
        sb.Append(string.Join('\n', produits));
        return sb.ToString();
    }

    public void EncoderProduit()
    {
        string[] optionsProduit = ["Produit", "Produit électronique"];
        int choix = Menu.Choisir("Type de produit ?", optionsProduit);

        string nom = LireTexte("Nom : ");
        decimal prix = LireDecimal("Prix : ");

        if (choix == 0)
        {
            produits.Add(new Produit(nom, prix));
            return;
        }

        string marque = LireTexte("Marque : ");
        int garantie = LireEntier("Garantie (mois) : ");
        produits.Add(new ProduitElectronique(nom, prix, marque, garantie));
    }

    public static string LireTexte(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
            Console.WriteLine("Valeur vide, réessayez.");
        }
    }

    public static decimal LireDecimal(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (decimal.TryParse(Console.ReadLine(), out decimal d) && d >= 0) return d;
            Console.WriteLine("Nombre invalide, réessayez.");
        }
    }

    public static int LireEntier(string message)
    {
        while (true)
        {
            Console.Write(message);
            if (int.TryParse(Console.ReadLine(), out int n) && n >= 0) return n;
            Console.WriteLine("Nombre invalide, réessayez.");
        }
    }

    public void SupprimerProduit()
    {
        int choix = Menu.Choisir("Quelle produit supprimer ?", ArrayListeProduits);
        produits.RemoveAt(choix);
    }

    public void ModifierPrixProduit()
    {
        int choix = Menu.Choisir("Modifier le prix de quelle produit ?", ArrayListeProduits);
        produits[choix].Prix = LireDecimal("Prix : ");
    }

    public void ModifierQttProduit()
    {
        int choix = Menu.Choisir("Modifier le quantité de quelle produit ?", ArrayListeProduits);
        if (produits[choix] is not ProduitElectronique)
        {
            Console.WriteLine("");
        }
    }

    public void AfficherProduit()
    {
        int choix = Menu.Choisir("Afficher le produit ?", ArrayListeProduits);
        var produit = produits[choix];
        Console.WriteLine("Produit:");
        Console.WriteLine($"{produit.Nom} {produit.Prix}");
    }
}