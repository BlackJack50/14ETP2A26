using Microsoft.EntityFrameworkCore;
using Taxiturne.Model.Interfaces;

namespace Taxiturne.Model.DAL
{
    public class CourseDAL : ICourseDAL
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public CourseDAL(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public IReadOnlyList<Course> ObtenirCoursesDemandees()
        {
            using var context = _contextFactory.CreateDbContext();

            return context.Courses
                .AsNoTracking()
                .Include(course => course.Client)
                .Include(course => course.CategorieDemandee)
                .Where(course => course.Statut == StatutCourse.Demandee)
                .OrderBy(course => course.DateHeurePriseEnCharge)
                .ToList();
        }

        public IReadOnlyList<Course> ObtenirSuivi()
        {
            using var context = _contextFactory.CreateDbContext();
            return context.Courses.AsNoTracking()
                .Include(c => c.Client)
                .Include(c => c.Chauffeur)
                .Include(c => c.CategorieDemandee)
                .Include(c => c.Historique.OrderBy(h => h.Id))
                .OrderBy(c => c.Statut == StatutCourse.Annulee || c.Statut == StatutCourse.Payee)
                .ThenBy(c => c.DateHeurePriseEnCharge)
                .ToList();
        }
    }
}
