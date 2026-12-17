using Taxiturne.Model;

namespace Taxiturne.Services;

public static class Facturation
{
    public static Facture Calculer(Course course, Compteur compteur, GrilleTarifaire grille)
    {
        var tarif = grille.Vehicules[course.CategorieDemandee.Nom];
        var km = compteur.MetresFactures / 1000m;
        var secondes = compteur.SecondesLentes;
        var lignes = new List<LigneFacture>
        {
            new("Prise en charge", Arrondir(grille.PriseEnCharge)),
            new($"Distance · {km:0.000} km × {tarif.PrixKm:F2} $", Arrondir(km * tarif.PrixKm)),
            Duree("Temps", secondes, grille.TempsMinute)
        };
        for (int i = 0; i < compteur.Attentes.Count; i++)
            lignes.Add(Duree($"Arrêt {i + 1}", compteur.Attentes[i], grille.AttenteMinute));

        AjouterSupplements(lignes, course, grille, tarif.BagagesInclus);
        var total = Finaliser(lignes, grille, course.Client.Type);
        return new Facture(lignes, total, compteur.Metres, compteur.Duree, compteur.Mode);
    }

    private static LigneFacture Duree(string nom, int secondes, decimal tarif) =>
        new($"{nom} · {secondes / 60} min {secondes % 60:00} s × {tarif:F2} $/min",
            Arrondir(secondes * tarif / 60));

    private static void AjouterSupplements(List<LigneFacture> lignes, Course course,
        GrilleTarifaire grille, int inclus)
    {
        int bagages = course.NombreBagages - inclus;
        int passagers = course.NombrePassagers - 4;
        if (bagages > 0)
            lignes.Add(new($"Bagages · {bagages} × {grille.Bagage:F2} $", Arrondir(bagages * grille.Bagage)));
        if (passagers > 0)
            lignes.Add(new($"Passagers · {passagers} × {grille.Passager:F2} $", Arrondir(passagers * grille.Passager)));
        if (course.AnimalABord)
            lignes.Add(new("Animal à bord", Arrondir(grille.Animal)));
        if (course.SiegeEnfantRequis)
            lignes.Add(new("Siège d’enfant", Arrondir(grille.Siege)));
        if (course.DepartAeroport)
            lignes.Add(new("Départ de l’aéroport", Arrondir(grille.Aeroport)));
        if (course.HorsZone)
            lignes.Add(new("Destination hors zone", Arrondir(grille.HorsZone)));
    }

    private static decimal Finaliser(List<LigneFacture> lignes, GrilleTarifaire grille, TypeClient type)
    {
        decimal sousTotal = lignes.Sum(l => l.Montant);
        decimal taux = grille.Rabais[type];
        decimal rabais = Arrondir(sousTotal * taux);
        lignes.Add(new("Sous-total", sousTotal));
        lignes.Add(new($"Rabais · {taux:P0}", -rabais));
        decimal total = sousTotal - rabais;
        if (total >= grille.Minimum)
            return total;

        lignes.Add(new("Ajustement au tarif minimum", grille.Minimum - total));
        return grille.Minimum;
    }

    private static decimal Arrondir(decimal montant) =>
        Math.Round(montant, 2, MidpointRounding.AwayFromZero);
}
