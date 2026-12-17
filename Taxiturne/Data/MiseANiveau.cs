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
        transaction.Commit();
    }
}
