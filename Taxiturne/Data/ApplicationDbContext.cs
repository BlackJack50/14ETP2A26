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

    public DbSet<GrilleStockee> Grilles { get; set; }
    public DbSet<EtatDate> Etats { get; set; }

    public override int SaveChanges()
    {
        foreach (var entree in ChangeTracker.Entries<Course>())
        {
            if (entree.State == EntityState.Added)
                entree.Entity.Historique.Add(new EtatDate { Statut = entree.Entity.Statut });
            if (entree.State != EntityState.Modified)
                continue;

            var statut = entree.Property(c => c.Statut);
            if (statut.OriginalValue is StatutCourse.Payee or StatutCourse.Annulee ||
                (statut.IsModified && !Transitions.Permise(statut.OriginalValue, statut.CurrentValue)))
                throw new InvalidOperationException("Modification de course refusée.");
        }
        return base.SaveChanges();
    }

    public void SeedData()
    {
        if (!Grilles.Any())
            Grilles.Add(new GrilleStockee());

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
