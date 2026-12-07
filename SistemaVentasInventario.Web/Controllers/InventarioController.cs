using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.ViewModels;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class InventarioController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly InventarioService _inventario;
    public InventarioController(ApplicationDbContext db, InventarioService inventario)
    {
        _db = db; _inventario = inventario;
    }

    public async Task<IActionResult> Index(int? producto)
    {
        var query = _db.MovimientosInventario.AsNoTracking().Include(x => x.Producto).Include(x => x.Usuario).AsQueryable();
        if (producto.HasValue) query = query.Where(x => x.IdProducto == producto);

        ViewBag.Producto = producto;
        ViewBag.Productos = new SelectList(
            await _db.Productos.AsNoTracking().OrderBy(x => x.Nombre).ToListAsync(),
            "IdProducto", "Nombre", producto);

        return View(await query.OrderByDescending(x => x.Fecha).ThenByDescending(x => x.IdMovimiento).Take(300).ToListAsync());
    }

    [Authorize(Roles="Administrador")]
    public async Task<IActionResult> Entrada()
    {
        await CargarProductos();
        return View(new InventarioEntradaViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Administrador")]
    public async Task<IActionResult> Entrada(InventarioEntradaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await CargarProductos(model.IdProducto);
            return View(model);
        }

        try
        {
            await _inventario.RegistrarEntradaAsync(model.IdProducto, model.Cantidad, model.Motivo, UserId());
            TempData["Ok"] = "Entrada de inventario registrada.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarProductos(model.IdProducto);
            return View(model);
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            ModelState.AddModelError(string.Empty, DatabaseErrors.Mensaje(ex));
            await CargarProductos(model.IdProducto);
            return View(model);
        }
    }

    private async Task CargarProductos(int? selected=null)
    {
        ViewBag.Productos = new SelectList(
            await _db.Productos.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Nombre).ToListAsync(),
            "IdProducto", "Nombre", selected);
    }

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
