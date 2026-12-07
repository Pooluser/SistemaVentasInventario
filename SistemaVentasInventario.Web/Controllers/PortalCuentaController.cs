using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.Portal;
using SistemaVentasInventario.Web.Services.Portal;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Cliente")]
public sealed class PortalCuentaController : PortalBaseController
{
    private readonly PortalCuentaService _cuentas;
    private readonly ApplicationDbContext _db;
    public PortalCuentaController(PortalCuentaService cuentas, ApplicationDbContext db, ILogger<PortalCuentaController> logger) : base(logger)
    { _cuentas = cuentas; _db = db; }
    [AllowAnonymous, HttpGet]
    public IActionResult Registro() => User.Identity?.IsAuthenticated == true ? RedirectToAction("Index", "Inicio") : View(new RegistroClienteVM());
    [AllowAnonymous, HttpPost, EnableRateLimiting("registro")]
    public async Task<IActionResult> Registro(RegistroClienteVM model)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
        if (ModelState.IsValid && await Intentar(async () => { await _cuentas.RegistrarAsync(model); }, true))
        { TempData["Ok"] = "Cuenta creada. Inicia sesión con tu usuario y contraseña."; return RedirectToAction("Login", "Account"); }
        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Index() => View(await _db.CuentasCliente.AsNoTracking().Include(x => x.Usuario).Include(x => x.Cliente)
        .SingleAsync(x => x.IdUsuario == UsuarioId));
    [HttpGet]
    public IActionResult Password() => View(new CambiarPasswordVM());
    [HttpPost, EnableRateLimiting("login")]
    public async Task<IActionResult> Password(CambiarPasswordVM model)
    {
        if (ModelState.IsValid && await Intentar(async () => { await _cuentas.CambiarPasswordAsync(UsuarioId, model); }, true))
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Ok"] = "Contraseña actualizada. Inicia sesión nuevamente.";
            return RedirectToAction("Login", "Account");
        }
        return View(model);
    }
}
