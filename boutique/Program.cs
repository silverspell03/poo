using boutique;

var liste = new List<Produit>
{
    new Produit("Laurence", 100),
    new Produit("Laurence", 200),
    new Produit("Laurence", 300),
    new ProduitElectronique("Connard", 0.1m, "connard", 12)
};

var stock = new Stock(liste);
string[] optionsMenu = [
    "Valeur totale du stock", 
    "Liste des produits", 
    "Encoder un produits",
    "Supprimer un produit",
    "Modifier prix d'un produit",
    "Modifier quantité d'un produit",
    "Afficher le détail d'un produit"];

while (true)
{
    Console.Clear();
    Console.WriteLine("GESTION D'UN STOCK");
    Console.WriteLine("---------------------");
    int choix = Menu.Choisir("Entrez l'action voulue: ", optionsMenu);

    switch (choix)
    {
        case 0:
            Console.WriteLine(stock.ValeurTotale());
            Console.ReadKey();
            break;
        case 1:
            Console.WriteLine(stock.ListeProduits());
            Console.ReadKey();
            break;
        case 2:
            stock.EncoderProduit();
            break;
        case 3:
            stock.SupprimerProduit();
            break;
        case 4:
            stock.ModifierPrixProduit();
            break;
        case 5:
            stock.ModifierQttProduit();
            break;
        case 6:
            stock.AfficherProduit();
            break;
        default:
            Console.WriteLine("Mauvaise action, retour au menu");
            break;
    }
}
