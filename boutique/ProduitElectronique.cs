namespace boutique;

public class ProduitElectronique(string nom, decimal prix, string marque, int garantie)
    : Produit(nom, prix)
{
    public string Marque { get; set; } = marque;
    public int Garantie { get; set; } = garantie;

    public override string ToString()
    {
        return $"{base.ToString()} | {Marque} | {Garantie}";
    }
}