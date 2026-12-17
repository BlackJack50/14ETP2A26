using System.Text.Json;

namespace Taxiturne.Model;

public enum TypeClient { Occasionnel, Membre, TransportAdapte }

public record TarifVehicule(decimal PrixKm, int BagagesInclus);

public class GrilleStockee
{
    public int Id { get; set; }
    public string Donnees { get; set; } = JsonSerializer.Serialize(new GrilleTarifaire());
}

public class GrilleTarifaire
{
    public decimal PriseEnCharge { get; set; } = 4.10m;
    public decimal TempsMinute { get; set; } = 0.75m;
    public decimal AttenteMinute { get; set; } = 0.90m;
    public decimal SeuilKmh { get; set; } = 20;
    public decimal Bagage { get; set; } = 1.50m;
    public decimal Passager { get; set; } = 2;
    public decimal Animal { get; set; } = 3;
    public decimal Siege { get; set; } = 5;
    public decimal Aeroport { get; set; } = 7;
    public decimal HorsZone { get; set; } = 10;
    public decimal Minimum { get; set; } = 8;

    public Dictionary<TypeClient, decimal> Rabais { get; set; } = new()
    {
        [TypeClient.Occasionnel] = 0,
        [TypeClient.Membre] = 0.05m,
        [TypeClient.TransportAdapte] = 0.15m
    };

    public Dictionary<string, TarifVehicule> Vehicules { get; set; } = new()
    {
        ["Berline"] = new(2.05m, 2),
        ["Familiale"] = new(2.40m, 4),
        ["Adapté"] = new(2.05m, 2),
        ["Écologique"] = new(1.85m, 2),
        ["Luxe"] = new(3.25m, 3)
    };
}
