using System.ComponentModel.DataAnnotations;

namespace glovo_AM.Models.Restaurant
{
    public class Restaurant
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [StringLength(200)]
        public string? Adresse { get; set; }  // <-- nullable
        [StringLength(100)]
        public string? Ville { get; set; }    // <-- nullable
        public string? Telephone { get; set; } // <-- nullable
        public string? Description { get; set; } // <-- nullable

        public List<Plat> Plats { get; set; } = new List<Plat>();
    }

}
