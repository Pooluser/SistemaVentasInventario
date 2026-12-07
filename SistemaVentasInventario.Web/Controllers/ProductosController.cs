using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class ProductosController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly AuditService _audit;

    public ProductosController(ApplicationDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<IActionResult> Index(string? q, int? categoria)
    {
        var query = _db.Productos.AsNoTracking().Include(x => x.Categoria).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(x => x.Codigo.Contains(q) || x.Nombre.Contains(q));
        }
        if (categoria.HasValue) query = query.Where(x => x.IdCategoria == categoria);
        ViewBag.Q = q;
        ViewBag.Categoria = categoria;
        await CargarCategorias(categoria);
        return View(await query.OrderBy(x => x.Nombre).ToListAsync());
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create()
    {
        await CargarCategorias();
        return View(new Producto());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Create(
        [Bind("Codigo,Nombre,IdCategoria,PrecioCompra,PrecioVenta,Stock,StockMinimo,Estado")] Producto model)
    {
        await ValidarAsync(model);
        if (!ModelState.IsValid)
        {
            await CargarCategorias(model.IdCategoria);
            return View(model);
        }

        model.FechaCreacion = DateTime.Now;
        _db.Productos.Add(model);
        if (model.Stock > 0)
        {
            // La navegación permite insertar producto y movimiento con un solo SaveChanges.
            _db.MovimientosInventario.Add(new MovimientoInventario
            {
                Producto = model,
                TipoMovimiento = "Entrada",
                Cantidad = model.Stock,
                StockAnterior = 0,
                StockNuevo = model.Stock,
                Motivo = "Stock inicial al registrar el producto",
                Fecha = model.FechaCreacion,
                IdUsuario = UserId()
            });
        }
        _audit.Agregar(UserId(), "Productos", "Crear", $"{model.Codigo} - {model.Nombre}");
        if (!await GuardarAsync())
        {
            // EF puede haber asignado una identidad antes de que se revirtiera la operación.
            model.IdProducto = 0;
            model.Movimientos.Clear();
            await CargarCategorias(model.IdCategoria);
            return View(model);
        }
        TempData["Ok"] = "Producto registrado.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.Productos.AsNoTracking().SingleOrDefaultAsync(x => x.IdProducto == id);
        if (item is null) return NotFound();
        await CargarCategorias(item.IdCategoria);
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Edit(int id,
        [Bind("IdProducto,Codigo,Nombre,IdCategoria,PrecioCompra,PrecioVenta,StockMinimo,Estado")] Producto model)
    {
        if (id != model.IdProducto) return BadRequest();
        var actual = await _db.Productos.FindAsync(id);
        if (actual is null) return NotFound();

        // El stock se modifica únicamente mediante ventas, anulaciones o entradas.
        model.Stock = actual.Stock;
        model.FechaCreacion = actual.FechaCreacion;
        await ValidarAsync(model, actual.IdCategoria);
        if (!ModelState.IsValid)
        {
            await CargarCategorias(model.IdCategoria);
            return View(model);
        }

        actual.Codigo = model.Codigo;
        actual.Nombre = model.Nombre;
        actual.IdCategoria = model.IdCategoria;
        actual.PrecioCompra = model.PrecioCompra;
        actual.PrecioVenta = model.PrecioVenta;
        actual.StockMinimo = model.StockMinimo;
        actual.Estado = model.Estado;
        _audit.Agregar(UserId(), "Productos", "Editar", $"{actual.Codigo} - {actual.Nombre}");
        if (!await GuardarAsync())
        {
            await CargarCategorias(model.IdCategoria);
            return View(model);
        }
        TempData["Ok"] = "Producto actualizado. El stock se mantiene; use Inventario para registrar entradas.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Toggle(int id)
    {
        var item = await _db.Productos.FindAsync(id);
        if (item is null) return NotFound();
        item.Estado = !item.Estado;
        _audit.Agregar(UserId(), "Productos", item.Estado ? "Activar" : "Desactivar", item.Nombre);
        if (!await GuardarAsync())
            TempData["Error"] = "No se pudo cambiar el estado. Actualice la lista e intente nuevamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidarAsync(Producto model, int? categoriaActual = null)
    {
        model.Codigo = model.Codigo?.Trim() ?? string.Empty;
        model.Nombre = model.Nombre?.Trim() ?? string.Empty;
        if (await _db.Productos.AnyAsync(x => x.Codigo == model.Codigo && x.IdProducto != model.IdProducto))
            ModelState.AddModelError(nameof(model.Codigo), "El código ya se encuentra registrado.");
        if (!await _db.Categorias.AnyAsync(x => x.IdCategoria == model.IdCategoria &&
            (x.Estado || x.IdCategoria == categoriaActual)))
            ModelState.AddModelError(nameof(model.IdCategoria), "Seleccione una categoría activa y existente.");
        if (decimal.Round(model.PrecioCompra, 2) != model.PrecioCompra)
            ModelState.AddModelError(nameof(model.PrecioCompra), "El precio admite como máximo dos decimales.");
        if (decimal.Round(model.PrecioVenta, 2) != model.PrecioVenta)
            ModelState.AddModelError(nameof(model.PrecioVenta), "El precio admite como máximo dos decimales.");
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

    private async Task CargarCategorias(int? selected = null)
    {
        ViewBag.Categorias = new SelectList(
            await _db.Categorias.AsNoTracking().Where(x => x.Estado || x.IdCategoria == selected)
                .OrderBy(x => x.Nombre).ToListAsync(), "IdCategoria", "Nombre", selected);
    }

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
