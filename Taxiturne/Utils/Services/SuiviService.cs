using System.IO;
using System.Text.Json;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;

namespace Taxiturne.Services;

public interface ISuiviService
{
    void Partir(int id);
    void Annuler(int id);
    void Terminer(int id);
    void Encaisser(int id);
    Task SimulerAsync(int id, TextReader source, IProgress<Facture> progression,
        Func<CancellationToken, Task> attendre, CancellationToken annulation);
}

public sealed class SuiviService(IAffectationSessionFactory sessions, IJournal journal) : ISuiviService
{
    public void Partir(int id) => Changer(id, StatutCourse.EnRouteVersClient);

    public void Annuler(int id) => Changer(id, StatutCourse.Annulee);

    public void Terminer(int id) => Changer(id, StatutCourse.Terminee);

    public void Encaisser(int id) => Changer(id, StatutCourse.Payee);

    public async Task SimulerAsync(int id, TextReader source, IProgress<Facture> progression,
        Func<CancellationToken, Task> attendre, CancellationToken annulation)
    {
        var lecteur = new LecteurCompteur(journal);
        Compteur? compteur = null;
        using var session = sessions.Ouvrir();
        var course = session.ObtenirCourse(id);
        if (course?.Statut != StatutCourse.EnRouteVersClient)
            throw new InvalidOperationException("Course indisponible.");
        var grille = session.ChargerGrille();
        journal.Info($"Début de lecture du compteur • course {id}");
        try
        {
            await foreach (var mesure in lecteur.LireAsync(source, attendre, annulation))
            {
                if (compteur == null)
                    compteur = new Compteur(mesure, grille.SeuilKmh);
                else
                    compteur.Avancer(mesure, grille.SeuilKmh);

                var facture = Facturation.Calculer(course, compteur, grille);
                EnregistrerMesure(session, course, facture);
                progression.Report(facture);
            }
        }
        catch (OperationCanceledException) when (annulation.IsCancellationRequested)
        {
            // Terminaison manuelle sur la dernière mesure validée.
        }
        finally
        {
            journal.Info($"Fin de lecture du compteur • course {id}");
        }
        if (compteur != null)
            Terminer(id);
    }

    private void EnregistrerMesure(IAffectationSession session, Course course, Facture facture)
    {
        course.FactureJson = JsonSerializer.Serialize(facture);
        if (course.Statut == StatutCourse.EnRouteVersClient)
        {
            SauvegarderEtat(session, course, StatutCourse.ClientABord);
            if (facture.Mode != ModeTarif.Attente)
                return;
        }

        var cible = facture.Mode == ModeTarif.Attente ? StatutCourse.ArretEnCours : StatutCourse.ClientABord;
        if (course.Statut == cible)
            session.Sauvegarder();
        else
            SauvegarderEtat(session, course, cible);
    }

    private void SauvegarderEtat(IAffectationSession session, Course course, StatutCourse cible)
    {
        Transitions.Appliquer(course, cible);
        session.Sauvegarder();
        journal.Info($"Course {course.Id} → {cible}");
    }

    private void Changer(int id, StatutCourse cible)
    {
        using var session = sessions.Ouvrir();
        var course = session.ObtenirCourse(id) ?? throw new InvalidOperationException("Course introuvable.");
        if (cible is StatutCourse.Payee or StatutCourse.Terminee && course.FactureJson == null)
            throw new InvalidOperationException("Facture absente.");
        SauvegarderEtat(session, course, cible);
    }
}
