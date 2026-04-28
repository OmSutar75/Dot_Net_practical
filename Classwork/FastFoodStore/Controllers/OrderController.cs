using Microsoft.AspNetCore.Mvc;

namespace FastFoodStore.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Details(int id)
        {
            // This represents the specific order summary page
            return View();
        }
    }
}
