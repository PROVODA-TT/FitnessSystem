using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.App.Controllers;

[Area("app")]
[Authorize(Roles = Roles.Client)]
public abstract class AppControllerBase : Controller
{
}

