using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class ClientesController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly AuditService _audit;

    public ClientesController(ApplicationDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Clientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(x => x.Nombre.Contains(q) || (x.Documento != null && x.Documento.Contains(q)));
        }
        ViewBag.Q = q;
        return View(await query.OrderBy(x => x.Nombre).ToListAsync());
    }

    public IActionResult Create() => View(new Cliente());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Documento,Telefono,Email,Direccion,Estado")] Cliente model)
    {
        NormalizarModelo(model);
        if (!ModelState.IsValid) return View(model);

        try
        {
            await GuardarClienteAsync(model, nuevo: true);
            TempData["Ok"] = "Cliente registrado.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(nameof(model.Documento), ex.Message);
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            ModelState.AddModelError(string.Empty, DatabaseErrors.Mensaje(ex));
        }
        return View(model);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Clientes.AsNoTracking().SingleOrDefaultAsync(x => x.IdCliente == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id,
        [Bind("IdCliente,Nombre,Documento,Telefono,Email,Direccion,Estado")] Cliente model)
    {
        if (id != model.IdCliente) return BadRequest();
        NormalizarModelo(model);
        if (!ModelState.IsValid) return View(model);

        try
        {
            if (!await GuardarClienteAsync(model, nuevo: false)) return NotFound();
            TempData["Ok"] = "Cliente actualizado.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(nameof(model.Documento), ex.Message);
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            ModelState.AddModelError(string.Empty, DatabaseErrors.Mensaje(ex));
        }
        return View(model);
    }

    private async Task<bool> GuardarClienteAsync(Cliente model, bool nuevo)
    {
        // No requiere índices, columnas ni restricciones nuevos en la BD.
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            if (model.Documento is not null)
            {
                // Bloquear la búsqueda y mantenerla hasta confirmar evita una carrera entre
                // la comprobación y el INSERT/UPDATE, incluso con la estructura original.
                var duplicado = await _db.Clientes.FromSqlInterpolated(
                    $"SELECT * FROM dbo.Clientes WITH (UPDLOCK, HOLDLOCK) WHERE Documento = {model.Documento} AND IdCliente <> {model.IdCliente}")
                    .AnyAsync();
                if (duplicado) throw new ReglaNegocioException("El documento ya está registrado.");
            }

            if (nuevo)
            {
                _db.Clientes.Add(model);
            }
            else
            {
                var actual = await _db.Clientes.FindAsync(model.IdCliente);
                if (actual is null) return false;
                actual.Nombre = model.Nombre;
                actual.Documento = model.Documento;
                actual.Telefono = model.Telefono;
                actual.Email = model.Email;
                actual.Direccion = model.Direccion;
                actual.Estado = model.Estado;
            }

            _audit.Agregar(UserId(), "Clientes", nuevo ? "Crear" : "Editar", model.Nombre);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return true;
        }
        catch
        {
            _db.ChangeTracker.Clear();
            throw;
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await _db.Clientes.FindAsync(id);
        if (item is null) return NotFound();
        item.Estado = !item.Estado;
        _audit.Agregar(UserId(), "Clientes", item.Estado ? "Activar" : "Desactivar", item.Nombre);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            _db.ChangeTracker.Clear();
            TempData["Error"] = DatabaseErrors.Mensaje(ex);
        }
        return RedirectToAction(nameof(Index));
    }

    private static string? Normalizar(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static void NormalizarModelo(Cliente model)
    {
        model.Nombre = model.Nombre?.Trim() ?? string.Empty;
        model.Documento = Normalizar(model.Documento);
        model.Telefono = Normalizar(model.Telefono);
        model.Email = Normalizar(model.Email);
        model.Direccion = Normalizar(model.Direccion);
    }
    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
