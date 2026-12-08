namespace paiement;

public abstract class MoyenPaiement(decimal montant, DateTime date)
{
    public decimal Montant { get; set; } = montant;
    public DateTime Date { get; set; } = date;

    public abstract bool Payer();


}