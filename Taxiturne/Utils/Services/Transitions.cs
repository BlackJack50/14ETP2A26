using Taxiturne.Model;
using static Taxiturne.Model.StatutCourse;

namespace Taxiturne.Services;

public static class Transitions
{
    public static bool Permise(StatutCourse actuel, StatutCourse cible) => actuel switch
    {
        Demandee => cible is Affectee or Annulee,
        Affectee => cible is EnRouteVersClient or Annulee,
        EnRouteVersClient => cible is ClientABord or Annulee,
        ClientABord => cible is ArretEnCours or Terminee,
        ArretEnCours => cible is ClientABord or Terminee,
        Terminee => cible == Payee,
        _ => false
    };

    public static void Appliquer(Course course, StatutCourse cible)
    {
        if (!Permise(course.Statut, cible))
            throw new InvalidOperationException("Transition refusée.");

        course.Statut = cible;
        course.Historique.Add(new EtatDate { Statut = cible });
        if (cible is Terminee or Annulee && course.Chauffeur != null)
            course.Chauffeur.EstDisponible = true;
    }
}
