using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class CategoriasController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly AuditService _audit;
    public CategoriasController(ApplicationDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Categorias.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(x => x.Nombre.Contains(q));
        }
        ViewBag.Q = q;
        return View(await query.OrderBy(x => x.Nombre).ToListAsync());
    }

    public IActionResult Create() => View(new Categoria());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nombre,Descripcion,Estado")] Categoria model)
    {
        NormalizarModelo(model);
        if (await _db.Categorias.AnyAsync(x => x.Nombre == model.Nombre))
            ModelState.AddModelError(nameof(model.Nombre), "Ya existe una categoría con ese nombre.");
        if (!ModelState.IsValid) return View(model);

        _db.Categorias.Add(model);
        _audit.Agregar(UserId(), "Categorías", "Crear", model.Nombre);
        if (!await GuardarAsync()) return View(model);
        TempData["Ok"] = "Categoría registrada.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Categorias.AsNoTracking().SingleOrDefaultAsync(x => x.IdCategoria == id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdCategoria,Nombre,Descripcion,Estado")] Categoria model)
    {
        if (id != model.IdCategoria) return BadRequest();
        var actual = await _db.Categorias.FindAsync(id);
        if (actual is null) return NotFound();
        NormalizarModelo(model);
        if (await _db.Categorias.AnyAsync(x => x.Nombre == model.Nombre && x.IdCategoria != id))
            ModelState.AddModelError(nameof(model.Nombre), "Ya existe una categoría con ese nombre.");
        if (!ModelState.IsValid) return View(model);

        actual.Nombre = model.Nombre;
        actual.Descripcion = model.Descripcion;
        actual.Estado = model.Estado;
        _audit.Agregar(UserId(), "Categorías", "Editar", actual.Nombre);
        if (!await GuardarAsync()) return View(model);
        TempData["Ok"] = "Categoría actualizada.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await _db.Categorias.FindAsync(id);
        if (item is null) return NotFound();
        item.Estado = !item.Estado;
        _audit.Agregar(UserId(), "Categorías", item.Estado ? "Activar" : "Desactivar", item.Nombre);
        if (!await GuardarAsync())
            TempData["Error"] = "No se pudo cambiar el estado. Actualice la lista e intente nuevamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> GuardarAsync()
    {
        try
        {
            // El registro y su auditoría se confirman juntos.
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

    private static string? Normalizar(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static void NormalizarModelo(Categoria model)
    {
        model.Nombre = model.Nombre?.Trim() ?? string.Empty;
        model.Descripcion = Normalizar(model.Descripcion);
    }
    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
