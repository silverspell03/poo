namespace boutique;

public class Produit(string nom, decimal prix)
{
    public string Nom { get; } = nom;

    private decimal _prix = Math.Max(0, prix);
    public decimal Prix
    {
        get => _prix;
        set => _prix = Math.Max(0, value);
    }

    public override string ToString()
    {
        return $"{Nom} | {Prix}";
    }
}