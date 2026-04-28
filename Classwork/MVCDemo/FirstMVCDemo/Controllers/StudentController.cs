using Microsoft.AspNetCore.Mvc;
using FirstMVCDemo.Models;
public class StudentController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}