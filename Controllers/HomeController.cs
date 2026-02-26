using Microsoft.AspNetCore.Mvc;

namespace FirstDotNetProject.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}