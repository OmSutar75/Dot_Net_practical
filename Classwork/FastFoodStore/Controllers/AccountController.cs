using Microsoft.AspNetCore.Mvc;

namespace FastFoodStore.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
           
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // 2. POST: Processes the form when the user clicks "Create Account"
        [HttpPost]
        public IActionResult Register(string fullName, string email, string password, string confirmPassword)
        {
            // Add your validation here (e.g., checking if password == confirmPassword)

            // In a real application, you would use ASP.NET Core Identity's UserManager here:
            // var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };
            // var result = await _userManager.CreateAsync(user, password);

            // Redirect to Login page after successful registration
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult EditProfile()
        {
            // In a real application, you would fetch the current user's details 
            // from the database here and pass them to the View using a ViewModel.
            return View();
        }

        // POST: Processes the form when the user clicks "Save Changes"
        [HttpPost]
        public IActionResult EditProfile(string firstName, string lastName, string email, string phone)
        {
            // Logic to update the user's details in the database goes here.

            // Redirect back to the profile page (or show a success message)
            return RedirectToAction("Index", "Account");
        }
    }
}
