namespace Taxiturne.Model
{
    public class Client
    {
        public TypeClient Type { get; set; }

        public int Id { get; set; }

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        public string Telephone { get; set; } = string.Empty;
    }
}
