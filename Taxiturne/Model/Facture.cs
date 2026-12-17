namespace Taxiturne.Model;

public record LigneFacture(string Libelle, decimal Montant);

public record Facture(List<LigneFacture> Lignes, decimal Total, long Metres, int Duree, ModeTarif Mode);
