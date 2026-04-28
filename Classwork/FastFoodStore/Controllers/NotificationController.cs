using Microsoft.AspNetCore.Mvc;

namespace FastFoodStore.Controllers
{
    public class NotificationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
