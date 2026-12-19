using System.IO;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Services;
using static Taxiturne.Model.StatutCourse;

namespace Taxiturne.Tests;

public class SimulationTests
{
    private readonly Course _course = new()
    {
        Id = 1, Statut = EnRouteVersClient, Client = new Client(), Chauffeur = new Chauffeur(),
        CategorieDemandee = new CategorieVehicule { Nom = "Berline" }
    };
    private readonly Mock<IAffectationSession> _session = new();
    private readonly Mock<IJournal> _journal = new();
    private readonly Mock<IProgress<Facture>> _progression = new();
    private readonly GrilleTarifaire _grille = new();
    private readonly SuiviService _service;

    public SimulationTests()
    {
        var factory = new Mock<IAffectationSessionFactory>();
        factory.Setup(f => f.Ouvrir()).Returns(_session.Object);
        _session.Setup(s => s.ObtenirCourse(1)).Returns(_course);
        _session.Setup(s => s.ChargerGrille()).Returns(_grille);
        _service = new SuiviService(factory.Object, _journal.Object);
    }

    private async Task Simuler(string lignes, CancellationToken jeton = default)
    {
        using var lecteur = new StringReader(LecteurCompteur.Entete + "\n" + lignes);
        await _service.SimulerAsync(1, lecteur, _progression.Object, _ => Task.CompletedTask, jeton);
    }

    [Fact]
    public async Task CoursePayee_RefuseUnNouveauCompteur()
    {
        _course.Statut = Payee;
        await Assert.ThrowsAsync<InvalidOperationException>(() => Simuler("0;0;0;0"));
        _session.Verify(s => s.Sauvegarder(), Times.Never);
    }

    [Fact]
    public void FactureAbsente_RefuseEncaissement()
    {
        _course.Statut = Terminee;
        Assert.Throws<InvalidOperationException>(() => _service.Encaisser(1));
        _session.Verify(s => s.Sauvegarder(), Times.Never);
    }

    [Fact]
    public async Task Antoine_SeptRejets_PaiementFigeEtChauffeurDisponibleAvantEncaissement()
    {
        _course.AnimalABord = true;
        await Simuler("0;0;0;0\n" + string.Concat(Enumerable.Repeat("erreur\n", 7)) + "500;7878;60;0");
        _journal.Verify(j => j.Avertir(It.IsAny<string>()), Times.Exactly(7));
        Assert.Equal(Terminee, _course.Statut);
        Assert.True(_course.Chauffeur!.EstDisponible);
        _grille.Animal = 75;
        _course.Chauffeur.EstDisponible = false;
        _service.Encaisser(1);
        Assert.Equal(23.25m, _course.Facture!.Total);
        Assert.False(_course.Chauffeur.EstDisponible);
        Assert.Equal(Payee, _course.Statut);
        Assert.Throws<InvalidOperationException>(() => _service.Encaisser(1));
        _session.Verify(s => s.Sauvegarder(), Times.Exactly(4));
    }

    [Fact]
    public async Task ArretAutomatiqueEtRetourABord()
    {
        await Simuler("0;0;0;0\n10;0;0;1\n20;0;0;1\n30;70;25;0");
        Assert.Equal(new[] { ClientABord, ArretEnCours, ClientABord, Terminee },
            _course.Historique.Select(h => h.Statut));
        _progression.Verify(p => p.Report(It.IsAny<Facture>()), Times.Exactly(4));
    }

    [Fact]
    public async Task TerminaisonManuelle_ConserveLaDerniereLigneLue()
    {
        using var arret = new CancellationTokenSource();
        _progression.Setup(p => p.Report(It.Is<Facture>(f => f.Duree == 10)))
            .Callback(() => arret.Cancel());
        await Simuler("0;0;0;0\n10;0;0;1\n20;70;25;0", arret.Token);
        Assert.Equal(Terminee, _course.Statut);
        Assert.Equal(10, _course.Facture!.Duree);
        Assert.Equal(0, _course.Facture.Metres);
    }

    [Fact]
    public async Task AucuneMesure_LeClientResteEnAttente()
    {
        await Assert.ThrowsAsync<InvalidDataException>(() => Simuler("incorrect"));
        Assert.Equal(EnRouteVersClient, _course.Statut);
        _session.Verify(s => s.Sauvegarder(), Times.Never);
    }

    [Fact]
    public async Task PremiereMesureEnArret_EnregistreLesDeuxTransitions()
    {
        await Simuler("0;0;0;1\n10;0;0;1");
        Assert.Equal(new[] { ClientABord, ArretEnCours, Terminee },
            _course.Historique.Select(h => h.Statut));
        _journal.Verify(j => j.Info("Course 1 → ClientABord"), Times.Once);
    }
}
