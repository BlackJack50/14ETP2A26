using Taxiturne.Model;
using Taxiturne.Services;

namespace Taxiturne.Tests;

public class FacturationTests
{
    private readonly GrilleTarifaire _grille = new();
    private readonly Course _course = new()
    {
        CategorieDemandee = new CategorieVehicule { Nom = "Berline" },
        Client = new Client()
    };

    private readonly Compteur _compteur = new(new Mesure(0, 0, 0, false));

    [Theory]
    [InlineData("Berline", 2, 205)]
    [InlineData("Familiale", 4, 240)]
    [InlineData("Adapté", 2, 205)]
    [InlineData("Écologique", 2, 185)]
    [InlineData("Luxe", 3, 325)]
    public void UnKilometre_AucunSupplementALaLimite(string categorie, int inclus, int cents)
    {
        _course.CategorieDemandee.Nom = categorie;
        _course.NombrePassagers = 4;
        _course.NombreBagages = inclus;
        _compteur.Avancer(new Mesure(100, 1000, 36, false), 20);
        var lignes = Facturation.Calculer(_course, _compteur, _grille).Lignes;
        Assert.Equal(cents / 100m, lignes[1].Montant);
        Assert.Equal("Sous-total", lignes[3].Libelle);
    }

    [Fact]
    public void RabaisDemiCent_ExactementAuMinimum_AucunAjustement()
    {
        _grille.PriseEnCharge = 8.50m;
        _grille.Minimum = 8.07m;
        _course.Client.Type = TypeClient.Membre;
        var facture = Facturation.Calculer(_course, _compteur, _grille);
        Assert.Equal(8.07m, facture.Total);
        Assert.Equal(-0.43m, facture.Lignes[^1].Montant);
    }

    [Fact]
    public void Sophie_Aeroport_RabaisSurSommeDesLignesArrondies()
    {
        _course.Client.Type = TypeClient.Membre;
        _course.DepartAeroport = true;
        _compteur.Avancer(new Mesure(600, 18694, 50, false), 20);
        _compteur.Avancer(new Mesure(900, 20, 2, false), 20);
        var facture = Facturation.Calculer(_course, _compteur, _grille);
        Assert.Equal(new[] { 4.10m, 38.32m, 3.75m, 7m, 53.17m, -2.66m },
            facture.Lignes.Select(l => l.Montant));
        Assert.Equal(50.51m, facture.Total);
    }

    [Fact]
    public void Martin_DeuxArretsEtDeuxSupplements()
    {
        _course.CategorieDemandee.Nom = "Familiale";
        _course.NombrePassagers = 6;
        _course.NombreBagages = 5;
        _compteur.Avancer(new Mesure(500, 12542, 65, false), 20);
        _compteur.Avancer(new Mesure(680, 0, 0, true), 20);
        _compteur.Avancer(new Mesure(880, 5, 1, false), 20);
        _compteur.Avancer(new Mesure(970, 0, 0, true), 20);
        var facture = Facturation.Calculer(_course, _compteur, _grille);
        Assert.Equal(new[] { 4.10m, 30.10m, 2.50m, 2.70m, 1.35m, 1.50m, 4m, 46.25m, 0m },
            facture.Lignes.Select(l => l.Montant));
        Assert.Equal(46.25m, facture.Total);
    }

    [Fact]
    public void Louise_MinimumApresRabais()
    {
        _course.CategorieDemandee.Nom = "Adapté";
        _course.Client.Type = TypeClient.TransportAdapte;
        _compteur.Avancer(new Mesure(50, 1298, 50, false), 20);
        var facture = Facturation.Calculer(_course, _compteur, _grille);
        Assert.Equal(2.25m, facture.Lignes[^1].Montant);
        Assert.Equal(8m, facture.Total);
    }

    [Fact]
    public void Luxe_DemiCentArrondiVersLeHaut_SiegeEtHorsZone()
    {
        _course.CategorieDemandee.Nom = "Luxe";
        _course.HorsZone = true;
        _course.SiegeEnfantRequis = true;
        _compteur.Avancer(new Mesure(30, 500, 60, false), 20);
        var facture = Facturation.Calculer(_course, _compteur, _grille);
        Assert.Equal(1.63m, facture.Lignes[1].Montant);
        Assert.Equal(20.73m, facture.Total);
    }
}
