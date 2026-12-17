namespace Taxiturne.Model;

public record Mesure(int Temps, int Metres, decimal Vitesse, bool EnArret);

public enum ModeTarif { Distance, Temps, Attente }

public sealed class Compteur
{
    public int Debut { get; init; }
    public int DernierTemps { get; private set; }
    public long Metres { get; private set; }
    public long MetresFactures { get; private set; }
    public int SecondesLentes { get; private set; }
    public List<int> Attentes { get; } = [];
    public ModeTarif Mode { get; private set; }
    public int Duree => DernierTemps - Debut;

    public Compteur(Mesure depart, decimal seuil = 20)
    {
        Mode = depart.EnArret ? ModeTarif.Attente
            : depart.Vitesse < seuil ? ModeTarif.Temps : ModeTarif.Distance;
        Debut = depart.Temps;
        DernierTemps = Debut;
    }

    public void Avancer(Mesure mesure, decimal seuil)
    {
        int secondes = mesure.Temps - DernierTemps;
        if (secondes <= 0)
            throw new ArgumentException("Temps non croissant.");

        DernierTemps = mesure.Temps;
        Metres += mesure.Metres;
        if (mesure.EnArret)
        {
            if (Mode != ModeTarif.Attente || Attentes.Count == 0)
                Attentes.Add(0);
            Attentes[^1] += secondes;
            Mode = ModeTarif.Attente;
        }
        else if (mesure.Vitesse < seuil)
        {
            SecondesLentes += secondes;
            Mode = ModeTarif.Temps;
        }
        else
        {
            MetresFactures += mesure.Metres;
            Mode = ModeTarif.Distance;
        }
    }
}
