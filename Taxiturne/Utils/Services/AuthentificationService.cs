
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;

namespace Taxiturne.Services
{
    public class AuthentificationService : IAuthentificationService
    {
        private readonly IUserDAL _userDAL;

        private readonly IJournal? _journal;

        public AuthentificationService(IUserDAL userDAL, IJournal? journal = null)
        {
            _userDAL = userDAL;
            _journal = journal;
        }

        public User? Authentifier(
            string? username,
            string? password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Refuser();
            }

            if (username.Length < 2)
            {
                return Refuser();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return Refuser();
            }

            return _userDAL.FindByUsernameAndPassword(
                username,
                password) ?? Refuser();
        }

        private User? Refuser()
        {
            _journal?.Avertir("Tentative de connexion échouée.");
            return null;
        }
    }
}
