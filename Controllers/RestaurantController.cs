using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using glovo_AM.Data;
using glovo_AM.Models.Restaurant;

using Microsoft.AspNetCore.Authorization;

namespace glovo_AM.Controllers
{
    //[Authorize(Roles = "Admin,Restaurant")]
    public class RestaurantController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RestaurantController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var restaurants = _context.Restaurants
                .Include(r => r.Plats)
                .ToList();

            return View(restaurants);
        }

        public IActionResult Details(int id)
        {
            var restaurant = _context.Restaurants
                .Include(r => r.Plats)
                .FirstOrDefault(r => r.Id == id);

            if (restaurant == null)
                return NotFound();

            return View(restaurant);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Restaurant restaurant)
        {
            if (!ModelState.IsValid)
                return View(restaurant);

            _context.Restaurants.Add(restaurant);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    

        // GET: Restaurant/Edit/5
        public IActionResult Edit(int id)
        {
            var restaurant = _context.Restaurants.Find(id);
            if (restaurant == null)
            {
                return NotFound();
            }
            return View(restaurant);
        }

        // POST: Restaurant/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Restaurant restaurant)
        {
            if (id != restaurant.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(restaurant);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Restaurants.Any(e => e.Id == restaurant.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(restaurant);
        }
        

        // GET: Restaurant/Delete/5
        public IActionResult Delete(int id)
        {
            var restaurant = _context.Restaurants.Find(id);
            if (restaurant == null) return NotFound();
            return View(restaurant);
        }

        // POST: Restaurant/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var restaurant = _context.Restaurants.Find(id);
            if (restaurant != null)
            {
                _context.Restaurants.Remove(restaurant);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
