using glovo_AM.Data;
using glovo_AM.Models.Commande;
using glovo_AM.Models.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace glovo_AM.Controllers
{

    //[Authorize(Roles = "Admin,Livreur")] 
    public class LivreurController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LivreurController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Livreur
        public IActionResult Index()
        {
            var livreurs = _context.Livreurs.ToList();
            return View(livreurs);
        }

        // GET: /Livreur/Create
        public IActionResult Create() => View();

        // POST: /Livreur/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Livreur livreur)
        {
            if (!ModelState.IsValid)
                return View(livreur);

            _context.Livreurs.Add(livreur);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Livreur/Edit/5
        public IActionResult Edit(int id)
        {
            var livreur = _context.Livreurs.Find(id);
            if (livreur == null) return NotFound();
            return View(livreur);
        }

        // POST: /Livreur/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Livreur livreur)
        {
            if (!ModelState.IsValid)
                return View(livreur);

            var l = _context.Livreurs.Find(livreur.Id);
            if (l == null) return NotFound();

            // Mettre à jour les propriétés
            l.Nom = livreur.Nom;
            l.Prenom = livreur.Prenom;
            l.Telephone = livreur.Telephone;
            l.Ville = livreur.Ville;
            l.Disponible = livreur.Disponible;

            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // GET: /Livreur/Details/5
        public IActionResult Details(int id)
        {
            var livreur = _context.Livreurs.Find(id);
            if (livreur == null) return NotFound();
            return View(livreur);
        }
        // GET: /Livreur/Delete/5
        public IActionResult Delete(int id)
        {
            var livreur = _context.Livreurs.Find(id);
            if (livreur == null) return NotFound();
            return View(livreur);
        }

        // POST: /Livreur/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var livreur = _context.Livreurs.Find(id);
            if (livreur != null)
            {
                _context.Livreurs.Remove(livreur);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
        // GET: /Livreur/Dashboard/5
        public IActionResult Dashboard(int id)
        {
            var livreur = _context.Livreurs.Find(id);
            if (livreur == null) return NotFound();

            // Récupérer les ventes/commandes pour ce livreur
            // Comme il n'y a pas de navigation property 'Commandes' dans Livreur (basé sur l'inspection précédente),
            // on requête directement le DbSet Commandes.
            var commandes = _context.Commandes
                                    .Include(c => c.Restaurant)
                                    .Where(c => c.LivreurId == id)
                                    .OrderByDescending(c => c.DateCommande)
                                    .ToList();

            ViewBag.Livreur = livreur;
            return View(commandes);
        }

        // POST: /Livreur/UpdateStatut
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatut(int commandeId, int livreurId, StatutCommande statut)
        {
            var commande = _context.Commandes.Find(commandeId);
            if (commande != null && commande.LivreurId == livreurId)
            {
                commande.Statut = statut;
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Dashboard), new { id = livreurId });
        }
    }
}
