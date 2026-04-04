using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

public class HomeController : ClientControllerBase
{
    public IActionResult Index()
    {
        return View();
    }
}
