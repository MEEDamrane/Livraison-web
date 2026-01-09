using Microsoft.AspNetCore.Mvc;
using glovo_AM.Data;
using glovo_AM.Models.Restaurant;

namespace glovo_AM.Controllers
{
    public class PlatController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PlatController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET
        public IActionResult Create(int restaurantId)
        {
            ViewBag.RestaurantId = restaurantId;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Plat plat)
        {
            Console.WriteLine("RestaurantId POST = " + plat.RestaurantId);

            if (!ModelState.IsValid)
            {
                ViewBag.RestaurantId = plat.RestaurantId;
                return View(plat);
            }

            _context.Plats.Add(plat);
            _context.SaveChanges();

            return RedirectToAction("Details", "Restaurant", new { id = plat.RestaurantId });
        }

    }
}
