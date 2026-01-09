namespace glovo_AM.Models.Users
{
    public class Client : ApplicationUser
    {
        // Propriétés spécifiques au client
        public string Adresse { get; set; }
        public string Telephone { get; set; }
    }
}
