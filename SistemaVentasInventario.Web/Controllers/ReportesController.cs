using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.ViewModels;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class ReportesController : Controller
{
    private readonly ApplicationDbContext _db;
    public ReportesController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Ventas(DateTime? desde, DateTime? hasta)
    {
        var d = (desde ?? DateTime.Today.AddDays(-30)).Date;
        var h = (hasta ?? DateTime.Today).Date;
        if (h < d) (d, h) = (h, d);
        if (!ModelState.IsValid)
            return View(new ReporteVentasViewModel { Desde = d, Hasta = h });
        var query = _db.Ventas.AsNoTracking().Include(x => x.Cliente).Include(x => x.Usuario)
            .Where(x => x.Fecha >= d);
        if (h < DateTime.MaxValue.Date)
        {
            var fin = h.AddDays(1);
            query = query.Where(x => x.Fecha < fin);
        }

        var ventas = await query.OrderByDescending(x => x.Fecha)
            .ThenByDescending(x => x.IdVenta).ToListAsync();

        return View(new ReporteVentasViewModel
        {
            Desde=d, Hasta=h, Ventas=ventas,
            Total=ventas.Where(x => x.Estado == "Registrada").Sum(x => x.Total)
        });
    }

    public async Task<IActionResult> BajoStock() =>
        View(await _db.Productos.AsNoTracking().Include(x => x.Categoria)
            .Where(x => x.Estado && x.Stock <= x.StockMinimo)
            .OrderBy(x => x.Stock).ToListAsync());
}
