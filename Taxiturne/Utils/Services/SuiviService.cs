using Taxiturne.Model;
using Taxiturne.Model.Interfaces;

namespace Taxiturne.Services;

public interface ISuiviService
{
    void Partir(int id);
    void Annuler(int id);
}

public sealed class SuiviService(IAffectationSessionFactory sessions, IJournal journal) : ISuiviService
{
    public void Partir(int id) => Changer(id, StatutCourse.EnRouteVersClient);

    public void Annuler(int id) => Changer(id, StatutCourse.Annulee);

    private void Changer(int id, StatutCourse cible)
    {
        using var session = sessions.Ouvrir();
        var course = session.ObtenirCourse(id) ?? throw new InvalidOperationException("Course introuvable.");
        Transitions.Appliquer(course, cible);
        session.Sauvegarder();
        journal.Info($"Course {id} → {cible}");
    }
}
