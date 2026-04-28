using Microsoft.AspNetCore.Mvc;

namespace FastFoodStore.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // 1. This handles the GET request (loading the web page)
        [HttpGet] // You don't strictly need this attribute, but it's good practice!
        public IActionResult Details(int id)
        {
            return View();
        }

        // 2. This handles the POST request (when the user clicks "Add to Order")
        [HttpPost] // THIS IS THE MAGIC FIX
        public IActionResult Details(int id, int quantity /* other form data */)
        {
            // Logic to save the item to the Cart database goes here

            // Redirect them to the cart page after adding
            return RedirectToAction("Index", "Cart");
        }
    }
}