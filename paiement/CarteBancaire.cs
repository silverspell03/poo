namespace paiement;

public class CarteBancaire(decimal montant,  DateTime date): MoyenPaiement(montant, date)
{
    public override bool Payer()
    {
        if (Montant < 10)
        {
            Log.SaveLog();
            return false;
        }
        LogPaiement();
        return true;
    }
}