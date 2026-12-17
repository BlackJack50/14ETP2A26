namespace Taxiturne.Model
{

    public class User
    {
        public int Id { get; set; } // Clé primaire

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty; // "Administrateur" ou "Repartiteur"
    }
}