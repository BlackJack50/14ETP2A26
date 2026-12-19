using Microsoft.EntityFrameworkCore;

namespace Taxiturne.Data;

public static class MiseANiveau
{
    public static void Appliquer(ApplicationDbContext contexte)
    {
        using var transaction = contexte.Database.BeginTransaction();
        contexte.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS Etats (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CourseId INTEGER NOT NULL REFERENCES Courses(Id) ON DELETE CASCADE,
                Statut INTEGER NOT NULL,
                Horodatage TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS IX_Etats_CourseId ON Etats(CourseId);
            INSERT INTO Etats(CourseId, Statut, Horodatage)
                SELECT Id, Statut, datetime('now','localtime') FROM Courses
                WHERE NOT EXISTS (SELECT 1 FROM Etats WHERE CourseId = Courses.Id);
            """);
        contexte.Database.ExecuteSqlRaw("""
            CREATE TABLE IF NOT EXISTS Grilles (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Donnees TEXT NOT NULL
            );
            """);
        var ancienneBase = contexte.Database.SqlQueryRaw<int>("""
            SELECT COUNT(*) AS Value FROM pragma_table_info('Courses') WHERE name = 'FactureJson'
            """).Single() == 0;
        if (ancienneBase)
        {
            contexte.Database.ExecuteSqlRaw("""
                ALTER TABLE Courses ADD COLUMN FactureJson TEXT NULL;
                ALTER TABLE Courses ADD COLUMN DepartAeroport INTEGER NOT NULL DEFAULT 0;
                ALTER TABLE Courses ADD COLUMN HorsZone INTEGER NOT NULL DEFAULT 0;
                ALTER TABLE Clients ADD COLUMN Type INTEGER NOT NULL DEFAULT 0;
                UPDATE Clients SET Type = 1 WHERE Prenom = 'Sophie' AND Nom = 'Caron';
                UPDATE Clients SET Type = 2 WHERE Prenom = 'Louise' AND Nom = 'Bergeron';
                UPDATE Courses SET DepartAeroport = 1 WHERE AdresseDepart = 'Aéroport Jean-Lesage';
                UPDATE Courses SET HorsZone = 1 WHERE AdresseDestination = 'Chute Montmorency';
                """);
        }
        transaction.Commit();
    }
}
