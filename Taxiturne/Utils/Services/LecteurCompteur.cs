using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using Taxiturne.Model;

namespace Taxiturne.Services;

public sealed class LecteurCompteur(IJournal journal)
{
    public const string Entete = "temps_s;distance_m;vitesse_kmh;en_arret";

    public async IAsyncEnumerable<Mesure> LireAsync(TextReader lecteur,
        Func<CancellationToken, Task> attendre, [EnumeratorCancellation] CancellationToken annulation = default)
    {
        if (await lecteur.ReadLineAsync(annulation) != Entete)
            throw new InvalidDataException("L’en-tête du fichier CSV est incorrect.");

        int precedent = -1;
        int numero = 1;
        while (await lecteur.ReadLineAsync(annulation) is { } ligne)
        {
            numero++;
            if (string.IsNullOrWhiteSpace(ligne))
                continue;
            if (precedent >= 0)
                await attendre(annulation);
            annulation.ThrowIfCancellationRequested();
            var mesure = Analyser(ligne);
            if (mesure == null || mesure.Temps <= precedent)
            {
                journal.Avertir($"Compteur • ligne {numero} ignorée.");
                continue;
            }
            precedent = mesure.Temps;
            yield return mesure;
        }

        if (precedent < 0)
            throw new InvalidDataException("Le fichier ne contient aucune mesure valide.");
    }

    private static Mesure? Analyser(string ligne)
    {
        var champs = ligne.Split(';');
        var culture = CultureInfo.InvariantCulture;
        if (champs.Length != 4 ||
            !int.TryParse(champs[0], NumberStyles.None, culture, out int temps) ||
            !int.TryParse(champs[1], NumberStyles.None, culture, out int metres) ||
            !decimal.TryParse(champs[2], NumberStyles.AllowDecimalPoint, culture, out var vitesse) ||
            champs[3] is not ("0" or "1"))
            return null;

        return new Mesure(temps, metres, vitesse, champs[3] == "1");
    }
}
