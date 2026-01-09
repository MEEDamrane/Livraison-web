using System.ComponentModel.DataAnnotations;

namespace glovo_AM.Models.Users
{
    public class Livreur
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nom { get; set; }

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; }

        [StringLength(100)]
        public string Telephone { get; set; }

        [StringLength(100)]
        public string Ville { get; set; }

        // Statut disponible ou occupé
        public bool Disponible { get; set; } = true;
    }
}
