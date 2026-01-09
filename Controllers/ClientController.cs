using Microsoft.AspNetCore.Mvc;
using glovo_AM.Data;

namespace glovo_AM.Controllers
{
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var restaurants = _context.Restaurants.Take(6).ToList();
            return View(restaurants);
        }
    }
}
