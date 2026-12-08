using paiement;

CarteBancaire cb = new CarteBancaire(10.3m, new DateTime());
cb.Payer();
cb.LogPaiement();
cb.ShowLog();