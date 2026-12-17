namespace Taxiturne.Model;

public class EtatDate
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public StatutCourse Statut { get; set; }
    public DateTime Horodatage { get; set; } = DateTime.Now;
}
