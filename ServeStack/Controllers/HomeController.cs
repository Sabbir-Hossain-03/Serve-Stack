using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServeStack.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext context;
        public HomeController(ApplicationDbContext _context)
        {
            context = _context;
        }

        public IActionResult Index()
        {
            var foodItems = context.FoodItems
                .Where(f => f.IsAvailable)
                .Take(6)
                .ToList();
            return View(foodItems);
        }
    }
}
