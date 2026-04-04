using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.App.Controllers;

public class HomeController : AppControllerBase
{
    public IActionResult Index()
    {
        return View();
    }
}

