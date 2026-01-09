using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using glovo_AM.Data;
using glovo_AM.Models.Commande;
using glovo_AM.Models.Users;
using glovo_AM.Models.Restaurant;
using Microsoft.EntityFrameworkCore;

namespace glovo_AM.Controllers
{
    public class CommandeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CommandeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Commandes
        public IActionResult Index()
        {
            var commandes = _context.Commandes
                .Select(c => new Commande
                {
                    Id = c.Id,
                    NomClient = c.NomClient,
                    Restaurant = c.Restaurant,
                    DateCommande = c.DateCommande,
                    Statut = c.Statut,
                    Details = c.Details,
                    Livreur = c.Livreur
                }).ToList();

            return View(commandes);
        }

        // GET: Create
        public IActionResult Create()
        {
            ViewData["Restaurants"] = _context.Restaurants.ToList();
            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Commande commande)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Restaurants"] = _context.Restaurants.ToList();
                return View(commande);
            }

            commande.DateCommande = DateTime.Now;
            commande.Statut = StatutCommande.EnCours;

            _context.Commandes.Add(commande);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        // GET: Assigner un livreur
        public IActionResult Assigner(int id)
        {
            var commande = _context.Commandes.Find(id);
            if (commande == null) return NotFound();

            var livreurs = _context.Livreurs.Where(l => l.Disponible).ToList();
            ViewData["Livreurs"] = livreurs;

            return View(commande);
        }
        // GET: Commandes/Details/5
        public IActionResult Details(int id)
        {
            var commande = _context.Commandes
                .Where(c => c.Id == id)
                .Select(c => new Commande
                {
                    Id = c.Id,
                    NomClient = c.NomClient,
                    Restaurant = c.Restaurant,
                    DateCommande = c.DateCommande,
                    Statut = c.Statut,
                    Details = c.Details,
                    Livreur = c.Livreur
                })
                .FirstOrDefault();

            if (commande == null)
            {
                return NotFound();
            }

            return View(commande);
        }


        // POST: Assigner un livreur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Assigner(int Id, int? LivreurId)
        {
            var commande = _context.Commandes.Find(Id);
            if (commande == null) return NotFound();

            if (LivreurId != null)
            {
                var livreur = _context.Livreurs.Find(LivreurId);
                if (livreur != null && livreur.Disponible)
                {
                    commande.LivreurId = livreur.Id;
                    commande.Statut = StatutCommande.EnCours;
                    livreur.Disponible = false;

                    _context.SaveChanges();
                }
            }

            return RedirectToAction(nameof(Index));
        }
        // GET: Commande/Edit/5
        public IActionResult Edit(int id)
        {
            var commande = _context.Commandes.Find(id);
            if (commande == null) return NotFound();
            ViewData["Restaurants"] = _context.Restaurants.ToList();
            ViewData["Livreurs"] = _context.Livreurs.ToList();
            return View(commande);
        }

        // POST: Commande/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Commande commande)
        {
            if (id != commande.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(commande);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Restaurants"] = _context.Restaurants.ToList();
            ViewData["Livreurs"] = _context.Livreurs.ToList();
            return View(commande);
        }

        // GET: Commande/Delete/5
        public IActionResult Delete(int id)
        {
            var commande = _context.Commandes
                .Include(c => c.Restaurant)
                .Include(c => c.Livreur)
                .FirstOrDefault(m => m.Id == id);
            if (commande == null) return NotFound();

            return View(commande);
        }

        // POST: Commande/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var commande = _context.Commandes.Find(id);
            if (commande != null)
            {
                _context.Commandes.Remove(commande);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
