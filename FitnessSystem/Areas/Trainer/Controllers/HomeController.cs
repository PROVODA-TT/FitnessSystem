using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Trainer.Controllers;

public class HomeController : TrainerControllerBase
{
    public IActionResult Index()
    {
        return View();
    }
}

