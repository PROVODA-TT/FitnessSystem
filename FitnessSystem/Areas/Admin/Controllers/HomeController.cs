using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Admin.Controllers;

public class HomeController : AdminControllerBase
{
    public IActionResult Index()
    {
        return View();
    }
}

