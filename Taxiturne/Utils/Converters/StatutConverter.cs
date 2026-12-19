using System.Globalization;
using System.Windows.Data;
using Taxiturne.Model;

namespace Taxiturne.Utils.Converters;

public sealed class StatutConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        StatutCourse.Demandee => "Demandée",
        StatutCourse.Affectee => "Affectée",
        StatutCourse.EnRouteVersClient => "Chauffeur en route",
        StatutCourse.ClientABord => "Client à bord",
        StatutCourse.ArretEnCours => "Arrêt en cours",
        StatutCourse.Terminee => "Terminée",
        StatutCourse.Payee => "Payée",
        StatutCourse.Annulee => "Annulée",
        _ => string.Empty
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
