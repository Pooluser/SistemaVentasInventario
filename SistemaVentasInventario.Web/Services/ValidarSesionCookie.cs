using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;

namespace SistemaVentasInventario.Web.Services;

public sealed class ValidarSesionCookie : CookieAuthenticationEvents
{
    public const string CredencialClaim = "SVI.Credencial";
    private readonly ApplicationDbContext _db;

    public ValidarSesionCookie(ApplicationDbContext db) => _db = db;

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;
        var idValido = int.TryParse(principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id);
        var usuario = idValido
            ? await _db.Usuarios.AsNoTracking().Include(x => x.Rol)
                .SingleOrDefaultAsync(x => x.IdUsuario == id)
            : null;

        // El salt cambia al restablecer la contraseña. Nunca se guarda su hash en la cookie.
        if (principal is null || usuario is null || !usuario.Estado || usuario.Rol is null ||
            usuario.Rol.Nombre is not ("Administrador" or "Vendedor" or "Cliente") ||
            (usuario.Rol.Nombre == "Cliente" && !await _db.CuentasCliente.AnyAsync(x => x.IdUsuario == usuario.IdUsuario && x.Cliente.Estado)) ||
            principal.FindFirstValue(ClaimTypes.Role) != usuario.Rol.Nombre ||
            principal.FindFirstValue(CredencialClaim) != usuario.PasswordSalt)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return;
        }

        if (principal.FindFirstValue(ClaimTypes.Name) != usuario.NombreUsuario ||
            principal.FindFirstValue(ClaimTypes.GivenName) != usuario.NombreCompleto)
        {
            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Name, usuario.NombreUsuario),
                new Claim(ClaimTypes.GivenName, usuario.NombreCompleto),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre),
                new Claim(CredencialClaim, usuario.PasswordSalt)
            }, CookieAuthenticationDefaults.AuthenticationScheme);
            context.ReplacePrincipal(new ClaimsPrincipal(identity));
            context.ShouldRenew = true;
        }
    }
}
