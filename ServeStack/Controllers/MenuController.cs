using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ServeStack.Controllers
{
    public class MenuController : Controller
    {
        private readonly ApplicationDbContext _context;
        public MenuController(ApplicationDbContext context)
        {
            context = _context;
        }
        public IActionResult Index()
        {
            

            // Fetch items with optional category filtering
            var foodItems = _context.FoodItems
                .Include(f => f.Category)
                .Where(f => f.IsAvailable)
                .ToList();

            return View(foodItems);
        }
    }
}
