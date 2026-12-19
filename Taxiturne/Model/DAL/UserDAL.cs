using Microsoft.EntityFrameworkCore;
using Taxiturne.Model.Interfaces;
using Taxiturne.Services;

namespace Taxiturne.Model.DAL
{
    public class UserDAL : IUserDAL
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public UserDAL(
            IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public User? FindByUsernameAndPassword(
            string username,
            string password)
        {
            using var context = _contextFactory.CreateDbContext();

            var utilisateur = context.Users
                .AsNoTracking()
                .FirstOrDefault(user =>
                    user.Username == username);
            return utilisateur != null && MotDePasse.Verifier(password, utilisateur.Password)
                ? utilisateur
                : null;
        }
    }
}
