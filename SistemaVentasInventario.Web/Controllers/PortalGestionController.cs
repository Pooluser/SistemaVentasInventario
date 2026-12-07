using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.Portal;
using SistemaVentasInventario.Web.Services.Portal;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Administrador,Vendedor")]
public sealed class PortalGestionController : PortalBaseController
{
    private readonly ApplicationDbContext _db;
    private readonly PortalPedidoService _pedidos;
    private readonly PortalCuentaService _cuentas;
    public PortalGestionController(ApplicationDbContext db, PortalPedidoService pedidos, PortalCuentaService cuentas, ILogger<PortalGestionController> logger) : base(logger)
    { _db = db; _pedidos = pedidos; _cuentas = cuentas; }

    [HttpGet]
    public async Task<IActionResult> Index(string? estado, bool revisarPagos = false, int pagina = 1)
    {
        var query = _db.PedidosCliente.AsNoTracking().Include(x => x.Pago).AsQueryable();
        if (!string.IsNullOrEmpty(estado)) query = query.Where(x => x.Estado == estado);
        if (revisarPagos) query = query.Where(x => x.Pago.Estado == "Reportado" || x.Pago.Estado == "ReembolsoPendiente");
        var paginas = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / 20m)); pagina = Math.Clamp(pagina, 1, paginas);
        return View(new ListaPedidosVM { Estado = estado, RevisarPagos = revisarPagos, Pagina = pagina, Paginas = paginas,
            Pedidos = await query.OrderByDescending(x => x.IdPedido).Skip((pagina - 1) * 20).Take(20).ToListAsync() });
    }
    [HttpGet]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await _db.PedidosCliente.AsNoTracking().Include(x => x.Pago).Include(x => x.Detalles).Include(x => x.Historial)
            .AsSplitQuery().SingleOrDefaultAsync(x => x.IdPedido == id);
        return pedido is null ? NotFound() : View(pedido);
    }
    [HttpPost]
    public async Task<IActionResult> Accion(AccionPedidoVM model)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Revisa los campos y vuelve a cargar el pedido.";
        else if (await Intentar(async () => { await _pedidos.GestionarAsync(UsuarioId, model); })) TempData["Ok"] = "Pedido actualizado.";
        return RedirectToAction(nameof(Detalle), new { id = model.Id });
    }
    [Authorize(Roles = "Administrador"), HttpGet]
    public async Task<IActionResult> Cuentas(string? buscar)
    {
        buscar = buscar?.Trim(); if (buscar?.Length > 80) buscar = buscar[..80];
        ViewBag.Buscar = buscar;
        var query = _db.CuentasCliente.AsNoTracking().Include(x => x.Usuario).Include(x => x.Cliente).AsQueryable();
        if (!string.IsNullOrEmpty(buscar)) query = query.Where(x => x.Usuario.NombreUsuario.Contains(buscar) || x.Cliente.Nombre.Contains(buscar));
        return View(await query.OrderBy(x => x.Cliente.Nombre).Take(100).ToListAsync());
    }
    [Authorize(Roles = "Administrador"), HttpGet]
    public async Task<IActionResult> Vincular()
    { var model = new VincularClienteVM(); await CargarClientes(model); return View(model); }
    [Authorize(Roles = "Administrador"), HttpPost]
    public async Task<IActionResult> Vincular(VincularClienteVM model)
    {
        if (ModelState.IsValid && await Intentar(async () => { await _cuentas.VincularAsync(UsuarioId, model); }, true))
        { TempData["Ok"] = "Cuenta habilitada. Entrega las credenciales al cliente de forma privada."; return RedirectToAction(nameof(Cuentas)); }
        await CargarClientes(model); return View(model);
    }
    private async Task CargarClientes(VincularClienteVM model) => model.Clientes = await _db.Clientes.AsNoTracking()
        .Where(x => x.Estado && !_db.CuentasCliente.Any(c => c.IdCliente == x.IdCliente)).OrderBy(x => x.Nombre).ToListAsync();
    [Authorize(Roles = "Administrador"), HttpPost]
    public async Task<IActionResult> EstadoCuenta(int idUsuario, bool activo)
    {
        if (!ModelState.IsValid) return BadRequest();
        if (await Intentar(async () => { await _cuentas.EstadoCuentaAsync(UsuarioId, idUsuario, activo); })) TempData["Ok"] = "Estado de cuenta actualizado.";
        return RedirectToAction(nameof(Cuentas));
    }
}
