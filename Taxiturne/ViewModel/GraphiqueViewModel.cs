using System.Windows;
using System.Windows.Media;
using Taxiturne.Model;
using Taxiturne.Utils;

namespace Taxiturne.ViewModel;

public sealed class GraphiqueViewModel : BaseViewModel
{
    private readonly List<(int Duree, decimal Montant)> _mesures = [];
    public PointCollection Points { get; private set; } = [];
    public decimal Maximum { get; private set; }
    public int Duree { get; private set; }
    public int? CourseId { get; private set; }

    public void Commencer(int id)
    {
        CourseId = id;
        _mesures.Clear();
        Points = [];
        Maximum = 0;
        Duree = 0;
        OnPropertyChanged(string.Empty);
    }

    public void Ajouter(Facture facture)
    {
        _mesures.Add((facture.Duree, facture.Total));
        Duree = Math.Max(1, facture.Duree);
        Maximum = Math.Max(1, Math.Max(Maximum, Math.Ceiling(facture.Total)));
        Points = new PointCollection(_mesures.Select(m => new Point(
            400.0 * m.Duree / Duree, 100 - 100 * (double)(m.Montant / Maximum))));
        OnPropertyChanged(string.Empty);
    }
}
