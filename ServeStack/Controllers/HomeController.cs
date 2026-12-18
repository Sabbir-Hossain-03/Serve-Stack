using Microsoft.AspNetCore.Mvc;

namespace ServeStack.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
