using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace SistemaVentasInventario.Web.Controllers;

[Authorize]
public class InicioController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        if (User.IsInRole("Cliente")) return RedirectToAction("Index", "Portal");
        if (User.IsInRole("Administrador") || User.IsInRole("Vendedor")) return View("~/Views/PortalGestion/Inicio.cshtml");
        return Forbid();
    }
}
