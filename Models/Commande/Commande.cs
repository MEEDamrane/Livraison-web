// Assurez-vous qu'il y a **un seul** using pour le namespace Restaurant
using glovo_AM.Models.Restaurant;
using glovo_AM.Models.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace glovo_AM.Models.Commande
{
    public enum StatutCommande
    {
        EnCours,
        Livre,
        Annule
    }

    public class Commande
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string NomClient { get; set; }

        public DateTime DateCommande { get; set; }

        [Required]
        public int RestaurantId { get; set; }

        public glovo_AM.Models.Restaurant.Restaurant? Restaurant { get; set; }

        public StatutCommande Statut { get; set; }

        [StringLength(300)]
        public string Details { get; set; }

        public int? LivreurId { get; set; }
        public Livreur? Livreur { get; set; }
    }

}
