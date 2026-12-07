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
public class VentasController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly VentaService _ventas;
    public VentasController(ApplicationDbContext db, VentaService ventas)
    {
        _db = db; _ventas = ventas;
    }

    public async Task<IActionResult> Index(string? q)
    {
        var query = _db.Ventas.AsNoTracking().Include(x => x.Cliente).Include(x => x.Usuario).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(x => x.NumeroVenta.Contains(q) || (x.Cliente != null && x.Cliente.Nombre.Contains(q)));
        ViewBag.Q = q;
        return View(await query.OrderByDescending(x => x.Fecha).ThenByDescending(x => x.IdVenta).Take(300).ToListAsync());
    }

    public async Task<IActionResult> Create()
    {
        var model = new VentaCreateViewModel();
        await Preparar(model);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VentaCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await Preparar(model);
            return View(model);
        }

        try
        {
            var id = await _ventas.RegistrarAsync(model, UserId());
            TempData["Ok"] = "Venta registrada correctamente.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await Preparar(model);
            return View(model);
        }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            ModelState.AddModelError(string.Empty, DatabaseErrors.Mensaje(ex));
            await Preparar(model);
            return View(model);
        }
    }

    public async Task<IActionResult> Details(int id)
    {
        var venta = await _db.Ventas.AsNoTracking().Include(x => x.Cliente).Include(x => x.Usuario)
            .Include(x => x.Detalles).ThenInclude(x => x.Producto)
            .FirstOrDefaultAsync(x => x.IdVenta == id);
        return venta is null ? NotFound() : View(venta);
    }

    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles="Administrador")]
    public async Task<IActionResult> Anular(int id)
    {
        try
        {
            await _ventas.AnularAsync(id, UserId());
            TempData["Ok"] = "Venta anulada y stock repuesto.";
        }
        catch (ReglaNegocioException ex) { TempData["Error"] = ex.Message; }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        {
            TempData["Error"] = DatabaseErrors.Mensaje(ex);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task Preparar(VentaCreateViewModel model)
    {
        model.Detalles ??= new List<VentaItemViewModel>();
        ViewBag.Clientes = new SelectList(
            await _db.Clientes.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Nombre).ToListAsync(),
            "IdCliente", "Nombre", model.IdCliente);

        model.ProductosDisponibles = await _db.Productos.AsNoTracking()
            .Where(x => x.Estado && x.Stock > 0).OrderBy(x => x.Nombre)
            .Select(x => new ProductoVentaOptionViewModel
            {
                IdProducto=x.IdProducto, Codigo=x.Codigo, Nombre=x.Nombre,
                PrecioVenta=x.PrecioVenta, Stock=x.Stock
            }).ToListAsync();
    }

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
