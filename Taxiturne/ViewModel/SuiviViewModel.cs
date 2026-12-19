using System.IO;
using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Services;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using static Taxiturne.Model.StatutCourse;

namespace Taxiturne.ViewModel;

public sealed class SuiviViewModel : BaseViewModel
{
    private readonly ICourseDAL _courses;
    private readonly ISuiviService _service;
    private readonly IFichierCompteur _fichiers;
    private readonly IJournal _journal;
    private Course? _selection;
    private CancellationTokenSource? _arret;
    private Facture? _mesure;

    public SuiviViewModel(ICourseDAL courses, ISuiviService service, IFichierCompteur fichiers, IJournal journal)
    {
        _courses = courses;
        _service = service;
        _fichiers = fichiers;
        _journal = journal;
        Partir = new RelayCommand(() => Executer(service.Partir), () => PeutPartir);
        Annuler = new RelayCommand(() => Executer(service.Annuler), () => PeutAnnuler);
        Encaisser = new RelayCommand(() => Executer(service.Encaisser), () => PeutEncaisser);
        Demarrer = new RelayCommand(Lancer, () => PeutDemarrer);
        Terminer = new RelayCommand(Finir, () => PeutTerminer);
        Actualiser = new RelayCommand(() => Recharger(), () => Libre);
        Recharger();
    }

    public event Action? DisponibilitesModifiees;
    public ICommand Partir { get; }
    public ICommand Annuler { get; }
    public ICommand Encaisser { get; }
    public ICommand Demarrer { get; }
    public ICommand Terminer { get; }
    public ICommand Actualiser { get; }

    public GraphiqueViewModel Graphique { get; } = new();
    public IReadOnlyList<Course> Courses { get; private set; } = [];
    public string Message { get; private set; } = string.Empty;
    public Course? Selection
    {
        get => _selection;
        set
        {
            if (_selection == value) return;
            _selection = value;
            _mesure = value?.Facture;
            Message = string.Empty;
            Notifier();
        }
    }

    public bool Libre => _arret == null;
    public bool Demande => Selection?.Statut == Demandee;
    public bool PeutPartir => Libre && Selection?.Statut == Affectee;
    public bool PeutAnnuler => Libre && Selection != null && Transitions.Permise(Selection.Statut, Annulee);
    public bool PeutDemarrer => Libre && Selection?.Statut == EnRouteVersClient;
    public bool PeutTerminer => _arret?.IsCancellationRequested != true &&
        Selection?.Statut is ClientABord or ArretEnCours;
    public bool PeutEncaisser => Libre && Selection?.Statut == Terminee;
    public bool AfficheFacture => Selection?.Statut is Terminee or Payee;
    public bool AfficheGraphique => Selection != null && Selection.Id == Graphique.CourseId && _mesure != null;
    public bool AfficheCompteur => _mesure != null;
    public Facture? Mesure => _mesure;
    public string Distance => $"{(_mesure?.Metres ?? 0) / 1000m:N3} km";
    public string Duree => TimeSpan.FromSeconds(_mesure?.Duree ?? 0).ToString("c");

    public void Recharger(int? id = null)
    {
        id ??= Selection?.Id;
        Courses = _courses.ObtenirSuivi();
        OnPropertyChanged(nameof(Courses));
        Selection = Courses.FirstOrDefault(c => c.Id == id) ?? Courses.FirstOrDefault();
    }

    private void Executer(Action<int> action)
    {
        if (Selection == null || !Libre) return;
        try
        {
            action(Selection.Id);
            Recharger();
            DisponibilitesModifiees?.Invoke();
        }
        catch (Exception erreur)
        {
            Recharger();
            Signaler(erreur);
        }
    }

    private void Finir()
    {
        if (_arret != null)
        {
            _arret.Cancel();
            Notifier();
        }
        else
            Executer(_service.Terminer);
    }

    private async void Lancer()
    {
        if (!PeutDemarrer || Selection == null) return;
        int id = Selection.Id;
        try
        {
            var chemin = _fichiers.Choisir();
            if (chemin == null) return;
            await LireAsync(id, chemin);
        }
        catch (Exception erreur)
        {
            Signaler(erreur);
        }
    }

    private async Task LireAsync(int id, string chemin)
    {
        using var arret = new CancellationTokenSource();
        _arret = arret;
        Graphique.Commencer(id);
        Message = string.Empty;
        Notifier();
        var progression = new Progress<Facture>(facture =>
        {
            if (_arret != arret) return;
            var statut = facture.Mode == ModeTarif.Attente ? ArretEnCours : ClientABord;
            if (Selection?.Statut != statut)
                Recharger(id);
            Graphique.Ajouter(facture);
            _mesure = facture;
            Notifier();
        });

        try
        {
            await Task.Run(async () =>
            {
                using var source = _fichiers.Ouvrir(chemin);
                await _service.SimulerAsync(id, source, progression,
                    jeton => Task.Delay(TimeSpan.FromSeconds(1), jeton), arret.Token);
            });
        }
        finally
        {
            _arret = null;
            Recharger(id);
            DisponibilitesModifiees?.Invoke();
            Notifier();
        }
    }

    private void Signaler(Exception erreur)
    {
        _journal.Erreur(erreur);
        Message = erreur switch
        {
            InvalidDataException => erreur.Message,
            System.Text.DecoderFallbackException => "Le fichier doit être encodé en UTF-8.",
            IOException or UnauthorizedAccessException => "Impossible de lire ce fichier. Vérifiez son emplacement et son accès.",
            _ => "Opération impossible. Actualisez la liste et réessayez."
        };
        Notifier();
    }

    private void Notifier()
    {
        OnPropertyChanged(string.Empty);
        CommandManager.InvalidateRequerySuggested();
    }
}
