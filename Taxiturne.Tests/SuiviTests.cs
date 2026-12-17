using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Services;
using static Taxiturne.Model.StatutCourse;

namespace Taxiturne.Tests;

public class SuiviTests
{
    [Fact]
    public void Annexe1_ToutesLesPairesDEtats()
    {
        HashSet<(StatutCourse, StatutCourse)> permises =
        [
            (Demandee, Affectee), (Demandee, Annulee),
            (Affectee, EnRouteVersClient), (Affectee, Annulee),
            (EnRouteVersClient, ClientABord), (EnRouteVersClient, Annulee),
            (ClientABord, ArretEnCours), (ClientABord, Terminee),
            (ArretEnCours, ClientABord), (ArretEnCours, Terminee), (Terminee, Payee)
        ];
        foreach (var origine in Enum.GetValues<StatutCourse>())
        foreach (var cible in Enum.GetValues<StatutCourse>())
        {
            var course = new Course { Statut = origine, Chauffeur = new Chauffeur() };
            if (permises.Contains((origine, cible)))
            {
                Transitions.Appliquer(course, cible);
                Assert.Equal(cible, course.Statut);
                Assert.Equal(cible, Assert.Single(course.Historique).Statut);
                Assert.Equal(cible is Terminee or Annulee, course.Chauffeur.EstDisponible);
            }
            else
            {
                Assert.Throws<InvalidOperationException>(() => Transitions.Appliquer(course, cible));
                Assert.Equal(origine, course.Statut);
                Assert.Empty(course.Historique);
            }
        }
    }

    [Fact]
    public void Annuler_LibereLeChauffeurEtSauvegardeUneSeuleFois()
    {
        var course = new Course { Statut = Affectee, Chauffeur = new Chauffeur() };
        var session = new Mock<IAffectationSession>();
        var factory = new Mock<IAffectationSessionFactory>();
        factory.Setup(f => f.Ouvrir()).Returns(session.Object);
        session.Setup(s => s.ObtenirCourse(2)).Returns(course);
        var service = new SuiviService(factory.Object, Mock.Of<IJournal>());
        service.Partir(2);
        Assert.False(course.Chauffeur.EstDisponible);
        service.Annuler(2);
        Assert.True(course.Chauffeur.EstDisponible);
        Assert.Throws<InvalidOperationException>(() => service.Annuler(2));
        session.Verify(s => s.Sauvegarder(), Times.Exactly(2));
    }
}
