using System.IO;
using System.Xml.Linq;

namespace Taxiturne.Services;

public record Chemins(string Base, string Journal)
{
    public static Chemins Charger()
    {
        var fichier = Path.Combine(AppContext.BaseDirectory, "App.config");
        using var flux = File.Exists(fichier)
            ? File.OpenRead(fichier)
            : typeof(Chemins).Assembly.GetManifestResourceStream("Taxiturne.App.config")!;
        var options = XDocument.Load(flux).Descendants("add")
            .ToDictionary(x => (string)x.Attribute("key")!, x => (string)x.Attribute("value")!);
        return new Chemins(Preparer(options["Base"]), Preparer(options["Journal"]));
    }

    private static string Preparer(string valeur)
    {
        var chemin = Path.GetFullPath(Environment.ExpandEnvironmentVariables(valeur), AppContext.BaseDirectory);
        Directory.CreateDirectory(Path.GetDirectoryName(chemin)!);
        return chemin;
    }
}
