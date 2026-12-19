using FoodOrderingSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ServeStack.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
