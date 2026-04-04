using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Trainer.Controllers;

[Area("trainer")]
[Authorize(Roles = Roles.Trainer)]
public abstract class TrainerControllerBase : Controller
{
}

