using Microsoft.AspNetCore.Mvc;

namespace MvcAppDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Non-SPA: Full page reload
        public IActionResult Hero(string name)
        {
            ViewBag.Name = name ?? "Guest";
            return View();
        }

        // SPA: Partial view returned via AJAX
        public IActionResult HeroPartial(string name)
        {
            ViewBag.Name = name ?? "Guest";
            return PartialView("_HeroPartial");
        }
    }
}
