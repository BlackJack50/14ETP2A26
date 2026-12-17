using System.IO;

namespace Taxiturne.Services;

public interface IJournal
{
    void Info(string message);
    void Avertir(string message);
    void Erreur(Exception erreur);
}

public sealed class Journal(string chemin) : IJournal
{
    private readonly object _verrou = new();

    public void Info(string message) => Ecrire("INFO", message);
    public void Avertir(string message) => Ecrire("WARNING", message);
    public void Erreur(Exception erreur) => Ecrire("ERROR", erreur.GetType().Name);

    private void Ecrire(string niveau, string message)
    {
        var ligne = $"{DateTimeOffset.Now:O} [{niveau}] {message}";
        try
        {
            lock (_verrou)
                File.AppendAllText(chemin, ligne + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceError(ligne);
        }
    }
}
