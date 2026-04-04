using FitnessSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessSystem.Areas.Client.Controllers;

[Area("client")]
[Authorize(Roles = Roles.Client)]
public abstract class ClientControllerBase : Controller
{
}
