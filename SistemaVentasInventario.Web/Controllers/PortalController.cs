using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.Portal;
using SistemaVentasInventario.Web.Services.Portal;

namespace SistemaVentasInventario.Web.Controllers;

[Authorize(Roles = "Cliente")]
public sealed class PortalController : PortalBaseController
{
    private readonly ApplicationDbContext _db;
    private readonly PortalPedidoService _pedidos;
    private readonly PortalOptions _options;
    public PortalController(ApplicationDbContext db, PortalPedidoService pedidos, IOptions<PortalOptions> options, ILogger<PortalController> logger) : base(logger)
    { _db = db; _pedidos = pedidos; _options = options.Value; }

    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Index(string? buscar, int? categoria, int pagina = 1)
    {
        buscar = buscar?.Trim(); if (buscar?.Length > 80) buscar = buscar[..80];
        var query = _db.Productos.AsNoTracking().Include(x => x.Categoria).Where(x => x.Estado && x.Categoria != null && x.Categoria.Estado);
        if (!string.IsNullOrEmpty(buscar)) query = query.Where(x => x.Nombre.Contains(buscar) || x.Codigo.Contains(buscar));
        if (categoria > 0) query = query.Where(x => x.IdCategoria == categoria);
        var paginas = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / 12m)); pagina = Math.Clamp(pagina, 1, paginas);
        return View(new CatalogoVM { Buscar = buscar, Categoria = categoria, Pagina = pagina, Paginas = paginas,
            Categorias = await _db.Categorias.AsNoTracking().Where(x => x.Estado).OrderBy(x => x.Nombre).ToListAsync(),
            Productos = await query.OrderBy(x => x.Nombre).ThenBy(x => x.IdProducto).Skip((pagina - 1) * 12).Take(12).ToListAsync() });
    }

    [HttpGet]
    public async Task<IActionResult> Carrito() => View(await _pedidos.CarritoAsync(UsuarioId));

    [HttpPost]
    public async Task<IActionResult> Agregar(int idProducto, int cantidad = 1)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Revisa la cantidad del producto.";
        else if (await Intentar(async () => { await _pedidos.CarritoCambiarAsync(UsuarioId, idProducto, cantidad, true); })) TempData["Ok"] = "Producto agregado al carrito.";
        return RedirectToAction(nameof(Carrito));
    }

    [HttpPost]
    public async Task<IActionResult> Actualizar(int idProducto, int cantidad)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Revisa la cantidad del producto.";
        else await Intentar(async () => { await _pedidos.CarritoCambiarAsync(UsuarioId, idProducto, cantidad, false); });
        return RedirectToAction(nameof(Carrito));
    }

    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var model = new CheckoutVM { ClaveCheckout = Guid.NewGuid() };
        await CargarCheckout(model);
        if (!model.Carrito.Disponible) { TempData["Error"] = "Revisa la disponibilidad de los productos antes de continuar."; return RedirectToAction(nameof(Carrito)); }
        model.Metodo = model.Metodos.FirstOrDefault()?.Codigo ?? "";
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutVM model)
    {
        var id = 0;
        if (ModelState.IsValid && await Intentar(async () => { id = await _pedidos.CrearAsync(UsuarioId, model); }, true))
        { TempData["Ok"] = "Pedido creado. Revisa las instrucciones de pago."; return RedirectToAction(nameof(Pedido), new { id }); }
        await CargarCheckout(model);
        ModelState.Remove(nameof(model.Huella));
        return View(model);
    }
    private async Task CargarCheckout(CheckoutVM model)
    {
        model.Carrito = await _pedidos.CarritoAsync(UsuarioId); model.Huella = model.Carrito.Huella;
        model.Metodos = _options.Metodos();
        model.Cliente = await _db.CuentasCliente.AsNoTracking().Where(x => x.IdUsuario == UsuarioId).Select(x => x.Cliente).SingleAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Pedidos(int pagina = 1)
    {
        var query = _db.PedidosCliente.AsNoTracking().Include(x => x.Pago).Where(x => x.IdUsuario == UsuarioId);
        var paginas = Math.Max(1, (int)Math.Ceiling(await query.CountAsync() / 20m)); pagina = Math.Clamp(pagina, 1, paginas);
        return View(new ListaPedidosVM { Pagina = pagina, Paginas = paginas,
            Pedidos = await query.OrderByDescending(x => x.IdPedido).Skip((pagina - 1) * 20).Take(20).ToListAsync() });
    }

    [HttpGet]
    public async Task<IActionResult> Pedido(int id)
    {
        var pedido = await _db.PedidosCliente.AsNoTracking().Include(x => x.Pago).Include(x => x.Detalles).Include(x => x.Historial)
            .AsSplitQuery().SingleOrDefaultAsync(x => x.IdPedido == id && x.IdUsuario == UsuarioId);
        return pedido is null ? NotFound() : View(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> Accion(AccionPedidoVM model)
    {
        if (!ModelState.IsValid) TempData["Error"] = "Revisa los datos y vuelve a cargar el pedido.";
        else if (await Intentar(async () => { await _pedidos.ClienteAccionAsync(UsuarioId, model); })) TempData["Ok"] = "Pedido actualizado.";
        return RedirectToAction(nameof(Pedido), new { id = model.Id });
    }
}
