using Microsoft.AspNetCore.Mvc;
using glovo_AM.Data;
using glovo_AM.Models.Commande;
using glovo_AM.Models.Restaurant;
using glovo_AM.Models.Users;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace glovo_AM.Controllers
{

    //[Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public AdminController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: Admin/Dashboard
        public IActionResult Dashboard()
        {
            // Comptages pour le dashboard
            var totalRestaurants = _dbContext.Restaurants.Count();
            var totalCommandes = _dbContext.Commandes.Count();
            var commandesEnCours = _dbContext.Commandes.Count(c => c.Statut == StatutCommande.EnCours);
            var commandesLivrees = _dbContext.Commandes.Count(c => c.Statut == StatutCommande.Livre);
            var commandesAnnulees = _dbContext.Commandes.Count(c => c.Statut == StatutCommande.Annule);
            var totalLivreurs = _dbContext.Livreurs.Count();
            var livreursDisponibles = _dbContext.Livreurs.Count(l => l.Disponible);

            // Passer les valeurs à la vue via ViewBag
            ViewBag.TotalRestaurants = totalRestaurants;
            ViewBag.TotalCommandes = totalCommandes;
            ViewBag.CommandesEnCours = commandesEnCours;
            ViewBag.CommandesLivrees = commandesLivrees;
            ViewBag.CommandesAnnulees = commandesAnnulees;
            ViewBag.TotalLivreurs = totalLivreurs;
            ViewBag.LivreursDisponibles = livreursDisponibles;

            return View();
        }
    }
}
