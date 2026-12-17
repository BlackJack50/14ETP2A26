using Taxiturne.Services;

using Microsoft.EntityFrameworkCore;
using Taxiturne.Data;
using Taxiturne.Model;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<CategorieVehicule> Categories { get; set; }
    public DbSet<Vehicule> Vehicules { get; set; }
    public DbSet<Chauffeur> Chauffeurs { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Course> Courses { get; set; }

    public void SeedData()
    {
        foreach (var user in Users)
        {
            if (!user.Password.StartsWith(MotDePasse.Prefixe, StringComparison.Ordinal))
                user.Password = MotDePasse.Hacher(user.Password);
        }
        SaveChanges();

        if (!Users.Any())
        {
            Users.AddRange(
                new User
                {
                    Prenom = "Hélène",
                    Nom = "Sarrazin",
                    Username = "hsarrazin",
                    Password = "pbkdf2-v1:7G8SUsECmNTG1Ns+j7kQK7lzyMdqCEys+xqwDGALblw8H9s+/xFaH1dciEt0GQe2",
                    Role = "Administrateur"
                },
                new User
                {
                    Prenom = "Marc",
                    Nom = "Tremblay",
                    Username = "mtremblay",
                    Password = "pbkdf2-v1:mOx7F/al0T+kNCBHvFLnvWeV7r1UkGRczmrWSQiOiFuJmsyRYbFWRKB1QmNdKqqh",
                    Role = "Repartiteur"
                }
            );

            SaveChanges();
        }

        if (!Courses.Any())
        {
            DonneesDeDepart.Ajouter(this);
        }
    }
}
