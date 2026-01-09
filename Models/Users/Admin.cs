namespace glovo_AM.Models.Users
{
    public class Admin : ApplicationUser
    {
        // Propriétés spécifiques à l'admin
        public string Poste { get; set; }
    }
}
