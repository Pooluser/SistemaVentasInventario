using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.ViewModels;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PasswordService _passwordService;
    private readonly AuditService _audit;
    private readonly ILogger<AccountController> _logger;

    public AccountController(ApplicationDbContext db, PasswordService passwordService,
        AuditService audit, ILogger<AccountController> logger)
    {
        _db = db;
        _passwordService = passwordService;
        _audit = audit;
        _logger = logger;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Inicio");
        return View("~/Views/PortalCuenta/Acceso.cshtml", new LoginViewModel());
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken, EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View("~/Views/PortalCuenta/Acceso.cshtml", model);
        var nombreUsuario = model.NombreUsuario.Trim();
        var usuario = await _db.Usuarios.AsNoTracking().Include(x => x.Rol)
            .SingleOrDefaultAsync(x => x.NombreUsuario == nombreUsuario && x.Estado);

        if (usuario?.Rol is null ||
            usuario.Rol.Nombre is not ("Administrador" or "Vendedor" or "Cliente") ||
            (usuario.Rol.Nombre == "Cliente" && !await _db.CuentasCliente.AnyAsync(x => x.IdUsuario == usuario.IdUsuario && x.Cliente.Estado)) ||
            !_passwordService.VerifyPassword(model.Password, usuario.PasswordHash, usuario.PasswordSalt))
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View("~/Views/PortalCuenta/Acceso.cshtml", model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.GivenName, usuario.NombreCompleto),
            new(ClaimTypes.Role, usuario.Rol.Nombre),
            new(ValidarSesionCookie.CredencialClaim, usuario.PasswordSalt)
        };

        // Si la auditoría falla, todavía no se ha emitido una cookie de acceso.
        await _audit.RegistrarAsync(usuario.IdUsuario, "Seguridad", "Login", "Inicio de sesión correcto.");
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties
            {
                IsPersistent = model.Recordarme,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(model.Recordarme ? 24 : 8)
            });
        return RedirectToAction("Index", "Inicio");
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        int? id = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var uid) ? uid : null;
        // Cerrar la sesión incluso si no se consigue registrar su auditoría.
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        try
        {
            await _audit.RegistrarAsync(id, "Seguridad", "Logout", "Cierre de sesión.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "No se pudo registrar la auditoría del cierre de sesión del usuario {UsuarioId}.", id);
        }
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View("~/Views/PortalCuenta/Denegado.cshtml");
}
