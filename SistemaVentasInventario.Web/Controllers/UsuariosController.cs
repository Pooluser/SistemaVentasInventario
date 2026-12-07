using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.ViewModels;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly PasswordService _passwordService;
    private readonly AuditService _audit;

    public UsuariosController(ApplicationDbContext db, PasswordService passwordService, AuditService audit)
    {
        _db = db;
        _passwordService = passwordService;
        _audit = audit;
    }

    public async Task<IActionResult> Index() =>
        View(await _db.Usuarios.AsNoTracking().Include(x => x.Rol).Where(x => x.Rol != null && (x.Rol.Nombre == "Administrador" || x.Rol.Nombre == "Vendedor")).OrderBy(x => x.NombreCompleto).ToListAsync());

    public async Task<IActionResult> Create()
    {
        await CargarRoles();
        return View(new UsuarioCreateViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioCreateViewModel model)
    {
        model.NombreCompleto = model.NombreCompleto?.Trim() ?? string.Empty;
        model.NombreUsuario = model.NombreUsuario?.Trim() ?? string.Empty;
        if (await _db.Usuarios.AnyAsync(x => x.NombreUsuario == model.NombreUsuario))
            ModelState.AddModelError(nameof(model.NombreUsuario), "El nombre de usuario ya existe.");
        if (!await _db.Roles.AnyAsync(x => x.IdRol == model.IdRol && (x.Nombre == "Administrador" || x.Nombre == "Vendedor")))
            ModelState.AddModelError(nameof(model.IdRol), "Seleccione un rol existente.");
        if (!ModelState.IsValid)
        {
            await CargarRoles(model.IdRol);
            return View(model);
        }

        var (hash, salt) = _passwordService.HashPassword(model.Password);
        var usuario = new Usuario
        {
            NombreCompleto = model.NombreCompleto,
            NombreUsuario = model.NombreUsuario,
            PasswordHash = hash,
            PasswordSalt = salt,
            IdRol = model.IdRol,
            Estado = true,
            FechaCreacion = DateTime.Now
        };
        _db.Usuarios.Add(usuario);
        _audit.Agregar(UserId(), "Usuarios", "Crear", usuario.NombreUsuario);
        if (!await GuardarAsync())
        {
            await CargarRoles(model.IdRol);
            return View(model);
        }
        TempData["Ok"] = "Usuario registrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var usuario = await _db.Usuarios.AsNoTracking().Include(x => x.Rol).SingleOrDefaultAsync(x => x.IdUsuario == id && x.Rol != null && x.Rol.Nombre != "Servicio");
        if (usuario is null || usuario.Rol?.Nombre == "Cliente") return NotFound();
        await CargarRoles(usuario.IdRol);
        return View(new UsuarioEditViewModel
        {
            IdUsuario = usuario.IdUsuario,
            NombreCompleto = usuario.NombreCompleto,
            IdRol = usuario.IdRol,
            Estado = usuario.Estado
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UsuarioEditViewModel model)
    {
        if (id != model.IdUsuario) return BadRequest();
        model.NombreCompleto = model.NombreCompleto?.Trim() ?? string.Empty;
        if (!ModelState.IsValid)
        {
            await CargarRoles(model.IdRol);
            return View(model);
        }

        try
        {
            await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            // Serializa cambios administrativos, incluso desde dos sesiones diferentes.
            var rolAdmin = await _db.Roles.FromSqlInterpolated(
                $"SELECT * FROM dbo.Roles WITH (UPDLOCK, HOLDLOCK) WHERE Nombre = {"Administrador"}")
                .SingleOrDefaultAsync();
            if (rolAdmin is null)
                throw new ReglaNegocioException("No existe el rol Administrador en la base de datos.");

            var actorId = UserId();
            if (!await _db.Usuarios.AnyAsync(x => x.IdUsuario == actorId && x.Estado && x.IdRol == rolAdmin.IdRol))
                throw new ReglaNegocioException("Su cuenta ya no tiene permisos de administrador. Inicie sesión nuevamente.");
            if (!await _db.Roles.AnyAsync(x => x.IdRol == model.IdRol && (x.Nombre == "Administrador" || x.Nombre == "Vendedor")))
                throw new ReglaNegocioException("Seleccione un rol existente.");

            var usuario = await _db.Usuarios.Include(x => x.Rol).SingleOrDefaultAsync(x => x.IdUsuario == id && x.Rol != null && (x.Rol.Nombre == "Administrador" || x.Rol.Nombre == "Vendedor"));
            if (usuario is null) return NotFound();
            if (id == actorId && (!model.Estado || model.IdRol != rolAdmin.IdRol))
                throw new ReglaNegocioException("No puede desactivar su propia cuenta ni quitarse el rol Administrador.");
            if (usuario.Estado && usuario.IdRol == rolAdmin.IdRol &&
                (!model.Estado || model.IdRol != rolAdmin.IdRol) &&
                !await _db.Usuarios.AnyAsync(x => x.IdUsuario != id && x.Estado && x.IdRol == rolAdmin.IdRol))
                throw new ReglaNegocioException("Debe conservar al menos un administrador activo.");

            usuario.NombreCompleto = model.NombreCompleto;
            usuario.IdRol = model.IdRol;
            usuario.Estado = model.Estado;
            _audit.Agregar(actorId, "Usuarios", "Editar", usuario.NombreUsuario);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            TempData["Ok"] = "Usuario actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            _db.ChangeTracker.Clear();
            ModelState.AddModelError(string.Empty, ex.Message);
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            _db.ChangeTracker.Clear();
            ModelState.AddModelError(string.Empty, DatabaseErrors.Mensaje(ex));
        }

        await CargarRoles(model.IdRol);
        return View(model);
    }

    public async Task<IActionResult> ResetPassword(int id)
    {
        var usuario = await _db.Usuarios.AsNoTracking().Include(x => x.Rol).SingleOrDefaultAsync(x => x.IdUsuario == id && x.Rol != null && x.Rol.Nombre != "Servicio");
        if (usuario is null) return NotFound();
        ViewBag.Usuario = usuario.NombreUsuario;
        return View(new ResetPasswordViewModel { IdUsuario = id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        var usuario = await _db.Usuarios.Include(x => x.Rol).SingleOrDefaultAsync(x => x.IdUsuario == model.IdUsuario && x.Rol != null && x.Rol.Nombre != "Servicio");
        if (usuario is null) return NotFound();
        ViewBag.Usuario = usuario.NombreUsuario;
        if (!ModelState.IsValid) return View(model);

        var (hash, salt) = _passwordService.HashPassword(model.Password);
        usuario.PasswordHash = hash;
        usuario.PasswordSalt = salt;
        _audit.Agregar(UserId(), "Usuarios", "Cambiar contraseña", usuario.NombreUsuario);
        if (!await GuardarAsync()) return View(model);
        TempData["Ok"] = "Contraseña actualizada. Las sesiones anteriores de esa cuenta deberán iniciar sesión de nuevo.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> GuardarAsync()
    {
        try
        {
            await _db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            _db.ChangeTracker.Clear();
            ModelState.AddModelError(string.Empty, DatabaseErrors.Mensaje(ex));
            return false;
        }
    }

    private async Task CargarRoles(int? selected = null)
    {
        ViewBag.Roles = new SelectList(await _db.Roles.AsNoTracking().Where(x => x.Nombre == "Administrador" || x.Nombre == "Vendedor").OrderBy(x => x.Nombre).ToListAsync(),
            "IdRol", "Nombre", selected);
    }

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
