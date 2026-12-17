using System.IO;
using System.Text;
using Microsoft.Win32;

namespace Taxiturne.Services;

public interface IFichierCompteur
{
    string? Choisir();
    TextReader Ouvrir(string chemin);
}

public sealed class FichierCompteur : IFichierCompteur
{
    public string? Choisir()
    {
        var dialogue = new OpenFileDialog
        {
            Title = "Choisir le fichier du compteur",
            Filter = "Fichier CSV (*.csv)|*.csv",
            CheckFileExists = true
        };
        return dialogue.ShowDialog() == true ? dialogue.FileName : null;
    }

    public TextReader Ouvrir(string chemin) =>
        new StreamReader(chemin, new UTF8Encoding(true, true), detectEncodingFromByteOrderMarks: false);
}
