using Microsoft.AspNetCore.Mvc;

namespace FastFoodStore.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
