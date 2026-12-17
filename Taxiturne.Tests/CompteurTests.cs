using System.IO;
using Taxiturne.Model;
using Taxiturne.Services;

namespace Taxiturne.Tests;

public class CompteurTests
{
    private readonly Mock<IJournal> _journal = new();
    private int _pauses;

    private async Task<List<Mesure>> Lire(string texte)
    {
        using var source = new StringReader(texte);
        var resultat = new List<Mesure>();
        var lecteur = new LecteurCompteur(_journal.Object);
        await foreach (var mesure in lecteur.LireAsync(source, _ =>
        {
            _pauses++;
            return Task.CompletedTask;
        }))
            resultat.Add(mesure);

        return resultat;
    }

    [Theory]
    [InlineData("")]
    [InlineData("erreur\n0;0;0;0")]
    [InlineData(LecteurCompteur.Entete + "\n\nabc")]
    public async Task FichierInvalide_RefusImmediat(string texte)
    {
        await Assert.ThrowsAsync<InvalidDataException>(() => Lire(texte));
        Assert.Equal(0, _pauses);
    }

    [Theory]
    [InlineData("10;1;2")]
    [InlineData("10;1;2;0;5")]
    [InlineData("-1;0;0;0")]
    [InlineData("10;-2;0;0")]
    [InlineData("10;2;-4;0")]
    [InlineData("10;2;1,5;0")]
    [InlineData("10;2;abc;0")]
    [InlineData("10;2;3;2")]
    [InlineData("0;2;3;1")]
    [InlineData("2;2;3;1")]
    public async Task LigneInvalide_UnAvertissementEtTempsPrecedentConserve(string ligne)
    {
        var mesures = await Lire($"{LecteurCompteur.Entete}\n2;0;0;0\n\n{ligne}\n22;15;17.3;0");
        Assert.Equal(2, mesures.Count);
        Assert.Equal(2, _pauses);
        _journal.Verify(j => j.Avertir(It.IsAny<string>()), Times.Once);
        var compteur = new Compteur(mesures[0]);
        compteur.Avancer(mesures[1], 20);
        Assert.Equal(20, compteur.SecondesLentes);
        Assert.Equal(17.3m, mesures[1].Vitesse);
    }

    [Fact]
    public void PremiereLigneImmobilisee_AfficheLeModeSansCreerDeFrais()
    {
        var compteur = new Compteur(new Mesure(0, 0, 0, true));
        Assert.Equal(ModeTarif.Attente, compteur.Mode);
        Assert.Empty(compteur.Attentes);
        compteur.Avancer(new Mesure(10, 0, 0, true), 20);
        Assert.Equal(10, Assert.Single(compteur.Attentes));
    }

    [Fact]
    public void SeuilExact_FactureLaDistanceEtRegroupeLesAttentesConsecutives()
    {
        var compteur = new Compteur(new Mesure(10, 30, 35, false));
        compteur.Avancer(new Mesure(20, 100, 20, false), 20);
        compteur.Avancer(new Mesure(30, 3, 25, true), 20);
        compteur.Avancer(new Mesure(40, 0, 0, true), 20);
        compteur.Avancer(new Mesure(50, 40, 19.99m, false), 20);
        compteur.Avancer(new Mesure(60, 0, 0, true), 20);
        Assert.Equal(143, compteur.Metres);
        Assert.Equal(100, compteur.MetresFactures);
        Assert.Equal(50, compteur.Duree);
        Assert.Equal(10, compteur.SecondesLentes);
        Assert.Equal(new[] { 20, 10 }, compteur.Attentes);
        Assert.Equal(ModeTarif.Attente, compteur.Mode);
    }
}
