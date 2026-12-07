using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.ViewModels;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    public HomeController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);
        var ventasHoy = _db.Ventas.Where(x => x.Fecha >= hoy && x.Fecha < manana && x.Estado == "Registrada");

        return View(new DashboardViewModel
        {
            Productos = await _db.Productos.CountAsync(x => x.Estado),
            Clientes = await _db.Clientes.CountAsync(x => x.Estado),
            ProductosBajoStock = await _db.Productos.CountAsync(x => x.Estado && x.Stock <= x.StockMinimo),
            VentasHoy = await ventasHoy.CountAsync(),
            TotalVentasHoy = await ventasHoy.SumAsync(x => (decimal?)x.Total) ?? 0,
            UltimasVentas = await _db.Ventas.Include(x => x.Cliente).Include(x => x.Usuario)
                .OrderByDescending(x => x.Fecha).Take(8).ToListAsync()
        });
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
