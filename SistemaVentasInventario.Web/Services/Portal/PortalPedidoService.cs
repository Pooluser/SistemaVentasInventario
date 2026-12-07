using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.Portal;

namespace SistemaVentasInventario.Web.Services.Portal;

public sealed class PortalPedidoService : PortalServiceBase
{
    private readonly PortalOptions _options;
    public PortalPedidoService(ApplicationDbContext db, AuditService audit, IOptions<PortalOptions> options) : base(db, audit) => _options = options.Value;

    public async Task<CarritoVM> CarritoAsync(int usuario)
    {
        var items = await Db.CarritoItems.AsNoTracking().Include(x => x.Producto).ThenInclude(x => x.Categoria)
            .Where(x => x.IdUsuario == usuario).OrderBy(x => x.IdProducto).ToListAsync();
        return new CarritoVM { Items = items, Huella = Huella(items) };
    }
    private static string Huella(IEnumerable<CarritoItem> items)
    {
        var texto = string.Join("|", items.OrderBy(x => x.IdProducto).Select(x =>
            $"{x.IdProducto}:{x.Cantidad}:{x.Producto.PrecioVenta.ToString("F2", CultureInfo.InvariantCulture)}"));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texto)));
    }

    public Task<bool> CarritoCambiarAsync(int usuario, int productoId, int cantidad, bool agregar) => Transaccion(async () =>
    {
        await CuentaBloqueada(usuario);
        if (cantidad < 0 || cantidad > 999 || (agregar && cantidad == 0)) throw new ReglaNegocioException("La cantidad debe estar entre 1 y 999; usa Quitar para eliminar.");
        var item = await Db.CarritoItems.SingleOrDefaultAsync(x => x.IdUsuario == usuario && x.IdProducto == productoId);
        if (cantidad == 0) { if (item != null) Db.CarritoItems.Remove(item); return true; }
        var producto = await Db.Productos.Include(x => x.Categoria).SingleOrDefaultAsync(x => x.IdProducto == productoId);
        if (producto is null || !producto.Estado || producto.Categoria?.Estado != true) throw new ReglaNegocioException("El producto ya no está disponible.");
        var nueva = cantidad + (agregar ? item?.Cantidad ?? 0 : 0);
        if (nueva > 999 || nueva > producto.Stock) throw new ReglaNegocioException($"Disponible: {producto.Stock}. Máximo por producto: 999.");
        if (item is null)
        {
            if (await Db.CarritoItems.CountAsync(x => x.IdUsuario == usuario) >= 100) throw new ReglaNegocioException("El carrito admite hasta 100 productos diferentes.");
            item = new CarritoItem { IdUsuario = usuario, IdProducto = productoId };
            Db.CarritoItems.Add(item);
        }
        item.Cantidad = nueva; item.FechaActualizacion = DateTime.UtcNow;
        return true;
    });

    public Task<int> CrearAsync(int usuario, CheckoutVM m) => Transaccion(async () =>
    {
        var cuenta = await CuentaBloqueada(usuario);
        if (m.ClaveCheckout == Guid.Empty) throw new ReglaNegocioException("Vuelve al carrito para confirmar tu pedido.");
        // Un reenvío de la misma confirmación devuelve el pedido ya creado.
        var existente = await Db.PedidosCliente.SingleOrDefaultAsync(x => x.IdUsuario == usuario && x.ClaveCheckout == m.ClaveCheckout);
        if (existente != null) return existente.IdPedido;
        var metodo = _options.Metodos().SingleOrDefault(x => x.Codigo == m.Metodo)
            ?? throw new ReglaNegocioException("Selecciona un método de pago habilitado.");
        if (string.IsNullOrWhiteSpace(cuenta.Cliente.Telefono) || string.IsNullOrWhiteSpace(cuenta.Cliente.Email))
            throw new ReglaNegocioException("Solicita al vendedor completar el teléfono y email de tu ficha.");
        var items = await Db.CarritoItems.Where(x => x.IdUsuario == usuario).OrderBy(x => x.IdProducto).ToListAsync();
        if (items.Count == 0 || items.Count > 100) throw new ReglaNegocioException("El carrito está vacío o supera los 100 productos.");
        decimal total = 0;
        foreach (var item in items)
        {
            var producto = await Db.Productos.FromSqlInterpolated(
                $"SELECT * FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = {item.IdProducto}")
                .Include(x => x.Categoria).SingleOrDefaultAsync();
            if (producto is null || !producto.Estado || producto.Categoria?.Estado != true || item.Cantidad < 1 || item.Cantidad > 999)
                throw new ReglaNegocioException("Hay un producto no disponible. Revisa el carrito.");
            if (producto.Stock < item.Cantidad) throw new ReglaNegocioException($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
            if (producto.PrecioVenta <= 0) throw new ReglaNegocioException("Hay un precio no válido. Contacta al vendedor.");
            item.Producto = producto;
            total += producto.PrecioVenta * item.Cantidad;
            if (total > 9999999999999999.99m) throw new ReglaNegocioException("El total supera el máximo permitido.");
        }
        if (m.Huella != Huella(items)) throw new ReglaNegocioException("El carrito o sus precios cambiaron. Revisa el total y vuelve a confirmar.");
        var ahora = DateTime.UtcNow;
        var pedido = new PedidoCliente { NumeroPedido = "TMP-" + Guid.NewGuid().ToString("N")[..20], IdUsuario = usuario,
            IdCliente = cuenta.IdCliente, NombreCliente = cuenta.Cliente.Nombre, Telefono = cuenta.Cliente.Telefono!, Email = cuenta.Cliente.Email!,
            Estado = "Pendiente", Total = total, Fecha = ahora, FechaActualizacion = ahora,
            ReservaHasta = ahora.AddHours(_options.HorasReserva), ClaveCheckout = m.ClaveCheckout,
            Pago = new PagoPedido { Metodo = metodo.Codigo, Estado = "Pendiente", Importe = total, Instrucciones = metodo.Instrucciones } };
        Db.PedidosCliente.Add(pedido);
        await Db.SaveChangesAsync();
        pedido.NumeroPedido = $"P-{ahora:yyyy}-{pedido.IdPedido:D6}";
        foreach (var item in items)
        {
            var p = item.Producto;
            var movimiento = new MovimientoInventario { IdProducto = p.IdProducto, TipoMovimiento = "Salida", Cantidad = item.Cantidad,
                StockAnterior = p.Stock, StockNuevo = p.Stock - item.Cantidad, Fecha = DateTime.Now, IdUsuario = usuario,
                Motivo = $"Reserva de pedido {pedido.NumeroPedido}" };
            p.Stock -= item.Cantidad;
            pedido.Detalles.Add(new DetallePedido { IdProducto = p.IdProducto, Codigo = p.Codigo, Nombre = p.Nombre, Cantidad = item.Cantidad,
                PrecioUnitario = p.PrecioVenta, Subtotal = p.PrecioVenta * item.Cantidad, MovimientoReserva = movimiento });
        }
        Db.CarritoItems.RemoveRange(items);
        Evento(pedido, usuario, "Cliente", "Pedido creado. Stock reservado; pago pendiente.");
        return pedido.IdPedido;
    });

    public Task<bool> ClienteAccionAsync(int usuario, AccionPedidoVM m) => Transaccion(async () =>
    {
        await CuentaBloqueada(usuario);
        var pedido = await BloquearPedido(m.Id, m.Version, usuario);
        if (pedido.Estado != "Pendiente") throw new ReglaNegocioException("El vendedor ya está atendiendo este pedido. Contacta con la tienda.");
        if (m.Accion == "Reportar")
        {
            if (pedido.ReservaHasta <= DateTime.UtcNow) throw new ReglaNegocioException("La reserva venció. No envíes dinero; contacta al vendedor si ya pagaste.");
            if (pedido.Pago.Metodo == "ContraEntrega" || pedido.Pago.Estado is not ("Pendiente" or "Rechazado"))
                throw new ReglaNegocioException("Este pago no admite un nuevo reporte.");
            pedido.Pago.ReferenciaCliente = Texto(m.Referencia, 80, "Número de operación");
            pedido.Pago.FechaReporte = DateTime.UtcNow; pedido.Pago.Estado = "Reportado"; pedido.Pago.Observacion = null;
            Evento(pedido, usuario, "Cliente", "Pago reportado; el vendedor debe verificar su recepción.");
        }
        else if (m.Accion == "Cancelar")
        {
            if (pedido.Pago.Estado is not ("Pendiente" or "Rechazado")) throw new ReglaNegocioException("Hay un pago en revisión o confirmado. Contacta al vendedor.");
            await Cancelar(pedido, usuario, "Cancelado", "Cliente", "Cancelación solicitada por el cliente.");
        }
        else throw new ReglaNegocioException("Operación no válida.");
        return true;
    });

    public Task<bool> GestionarAsync(int actor, AccionPedidoVM m) => Transaccion(async () =>
    {
        var admin = await Personal(actor);
        var pedido = await BloquearPedido(m.Id, m.Version);
        var pago = pedido.Pago;
        switch (m.Accion)
        {
            case "ConfirmarPago":
                if (PortalTexto.Cerrado(pedido.Estado) || pago.Estado is not ("Pendiente" or "Reportado" or "Rechazado"))
                    throw new ReglaNegocioException("El pago no puede confirmarse en su estado actual.");
                if (pedido.Estado == "Pendiente" && pedido.ReservaHasta <= DateTime.UtcNow && pago.Estado != "Reportado")
                    throw new ReglaNegocioException("La reserva venció. Resuelve el abono con el cliente antes de crear otro pedido.");
                if (pago.Metodo != "ContraEntrega" && pago.Estado != "Reportado")
                    throw new ReglaNegocioException("El cliente debe reportar primero la operación para su verificación.");
                var referencia = Texto(m.Referencia, 120, "Referencia verificada o recibo de caja").ToUpperInvariant();
                if (await Db.PagosPedido.AnyAsync(x => x.Metodo == pago.Metodo && x.ReferenciaVerificada == referencia && x.IdPedido != pedido.IdPedido))
                    throw new ReglaNegocioException("Esa referencia ya está asociada a otro pago. Verifica el identificador completo.");
                await CrearVenta(pedido, actor);
                pago.Estado = "Confirmado"; pago.ReferenciaVerificada = referencia; pago.FechaConfirmacion = DateTime.UtcNow;
                pago.IdUsuarioConfirma = actor; pago.Observacion = null;
                if (pedido.Estado == "Pendiente") pedido.Estado = "Confirmado";
                Evento(pedido, actor, "Personal", "Recepción del pago confirmada por el vendedor.");
                break;
            case "RechazarPago":
                if (PortalTexto.Cerrado(pedido.Estado) || pago.Estado != "Reportado") throw new ReglaNegocioException("No hay un reporte de pago pendiente de revisión.");
                pago.Observacion = Texto(m.Nota, 300, "Motivo del rechazo"); pago.Estado = "Rechazado";
                // Dar tiempo para corregir un reporte rechazado sin perder la reserva de inmediato.
                if (pedido.ReservaHasta < DateTime.UtcNow.AddHours(2)) pedido.ReservaHasta = DateTime.UtcNow.AddHours(2);
                Evento(pedido, actor, "Personal", "Reporte de pago rechazado. Revisa la observación del vendedor.");
                break;
            case "Confirmar":
                if (pedido.Estado != "Pendiente" || (pago.Metodo != "ContraEntrega" && pago.Estado != "Confirmado"))
                    throw new ReglaNegocioException("Confirma primero el pago, excepto en pago al recoger.");
                if (pedido.ReservaHasta <= DateTime.UtcNow) throw new ReglaNegocioException("La reserva venció.");
                pedido.Estado = "Confirmado"; Evento(pedido, actor, "Personal", "El vendedor aceptó el pedido."); break;
            case "Preparar":
                if (pedido.Estado != "Confirmado") throw new ReglaNegocioException("Solo puede prepararse un pedido confirmado.");
                pedido.Estado = "Preparando"; Evento(pedido, actor, "Personal", "Tu pedido está en preparación."); break;
            case "Listo":
                if (pedido.Estado != "Preparando") throw new ReglaNegocioException("El pedido debe estar en preparación.");
                pedido.Estado = "Listo"; Evento(pedido, actor, "Personal", "Tu pedido está listo para recoger."); break;
            case "Entregar":
                if (pedido.Estado != "Listo" || pago.Estado != "Confirmado" || pedido.IdVenta is null)
                    throw new ReglaNegocioException("Para entregar, el pedido debe estar listo y su pago confirmado.");
                pedido.Estado = "Entregado"; Evento(pedido, actor, "Personal", "Pedido entregado al cliente."); break;
            case "Cancelar":
                if (pago.Estado == "Reportado") throw new ReglaNegocioException("Revisa el pago reportado antes de cancelar.");
                if (pago.Estado == "Confirmado" && !admin) throw new ReglaNegocioException("Solo un administrador puede cancelar un pedido pagado.");
                await Cancelar(pedido, actor, "Cancelado", "Personal", Texto(m.Nota, 250, "Motivo de cancelación")); break;
            case "Reembolsar":
                if (!admin || pedido.Estado != "Cancelado" || pago.Estado != "ReembolsoPendiente")
                    throw new ReglaNegocioException("Solo un administrador puede confirmar un reembolso pendiente.");
                pago.ReferenciaReembolso = Texto(m.Referencia, 120, "Referencia del reembolso realizado");
                pago.FechaReembolso = DateTime.UtcNow; pago.IdUsuarioReembolsa = actor; pago.Estado = "Reembolsado";
                Evento(pedido, actor, "Personal", "El administrador registró la devolución del dinero."); break;
            default: throw new ReglaNegocioException("Operación no válida.");
        }
        return true;
    });

    private async Task<PedidoCliente> BloquearPedido(int id, string? version = null, int? propietario = null)
    {
        // El filtro de propietario se aplica dentro de la consulta, no desde un IdUsuario enviado por el navegador.
        var query = Db.PedidosCliente.FromSqlInterpolated(
            $"SELECT * FROM dbo.PedidosCliente WITH (UPDLOCK, HOLDLOCK) WHERE IdPedido = {id}");
        var pedido = await query.Where(x => propietario == null || x.IdUsuario == propietario).SingleOrDefaultAsync()
            ?? throw new ReglaNegocioException("No se encontró el pedido.");
        if (version != null && Convert.ToBase64String(pedido.Version) != version)
            throw new ReglaNegocioException("Otro usuario actualizó el pedido. Recarga y revisa su estado antes de continuar.");
        await Db.Entry(pedido).Reference(x => x.Pago).LoadAsync();
        await Db.Entry(pedido).Collection(x => x.Detalles).LoadAsync();
        if (pedido.Pago is null || pedido.Detalles.Count == 0) throw new ReglaNegocioException("El pedido tiene datos incompletos; solicita una revisión.");
        return pedido;
    }

    private async Task CrearVenta(PedidoCliente pedido, int actor)
    {
        if (pedido.IdVenta != null) throw new ReglaNegocioException("El pedido ya tiene una venta asociada.");
        if (pedido.Pago.Importe != pedido.Total || pedido.Total != pedido.Detalles.Sum(x => x.Subtotal))
            throw new ReglaNegocioException("El importe del pedido es inconsistente.");
        var fecha = DateTime.Now;
        var venta = new Venta { NumeroVenta = "TMP-" + Guid.NewGuid().ToString("N")[..20], Fecha = fecha, IdCliente = pedido.IdCliente,
            IdUsuario = actor, Estado = "Registrada", Total = pedido.Total, Observacion = $"Pedido web {pedido.NumeroPedido}" };
        Db.Ventas.Add(venta);
        await Db.SaveChangesAsync();
        venta.NumeroVenta = $"V-{fecha:yyyy}-{venta.IdVenta:D6}";
        foreach (var d in pedido.Detalles.OrderBy(x => x.IdProducto))
        {
            Db.DetallesVenta.Add(new DetalleVenta { IdVenta = venta.IdVenta, IdProducto = d.IdProducto,
                Cantidad = d.Cantidad, PrecioUnitario = d.PrecioUnitario, Subtotal = d.Subtotal });
            var movimiento = await Db.MovimientosInventario.SingleAsync(x => x.IdMovimiento == d.IdMovimientoReserva);
            if (movimiento.IdVenta != null) throw new ReglaNegocioException("La reserva ya está vinculada a una venta.");
            movimiento.IdVenta = venta.IdVenta;
            // El stock se descontó al reservar; aquí NO se descuenta otra vez.
        }
        pedido.IdVenta = venta.IdVenta;
    }

    private async Task Cancelar(PedidoCliente pedido, int actor, string estado, string tipoActor, string motivo)
    {
        if (PortalTexto.Cerrado(pedido.Estado)) throw new ReglaNegocioException("El pedido ya está cerrado. Los pedidos entregados requieren una devolución presencial.");
        if (pedido.Pago.Estado == "Reportado") throw new ReglaNegocioException("Resuelve el pago en revisión antes de cancelar.");
        foreach (var d in pedido.Detalles.OrderBy(x => x.IdProducto))
        {
            var producto = await Db.Productos.FromSqlInterpolated(
                $"SELECT * FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = {d.IdProducto}").SingleAsync();
            if (d.Cantidad <= 0 || producto.Stock > int.MaxValue - d.Cantidad) throw new ReglaNegocioException("No se pudo reponer el stock; solicita una revisión.");
            var anterior = producto.Stock; producto.Stock += d.Cantidad;
            Db.MovimientosInventario.Add(new MovimientoInventario { IdProducto = d.IdProducto, TipoMovimiento = "Entrada", Cantidad = d.Cantidad,
                StockAnterior = anterior, StockNuevo = producto.Stock, Fecha = DateTime.Now, IdUsuario = actor, IdVenta = pedido.IdVenta,
                Motivo = $"{estado}: {pedido.NumeroPedido}" });
        }
        if (pedido.IdVenta.HasValue)
        {
            var venta = await Db.Ventas.SingleAsync(x => x.IdVenta == pedido.IdVenta.Value);
            if (venta.Estado != "Registrada") throw new ReglaNegocioException("La venta asociada ya fue anulada. Revisa el inventario antes de continuar.");
            venta.Estado = "Anulada";
        }
        if (pedido.Pago.Estado == "Confirmado") pedido.Pago.Estado = "ReembolsoPendiente";
        pedido.Estado = estado;
        Evento(pedido, actor, tipoActor, motivo);
    }

    private void Evento(PedidoCliente pedido, int actor, string tipoActor, string descripcion)
    {
        pedido.FechaActualizacion = DateTime.UtcNow;
        // Fuerza UPDATE también en cambios exclusivos del pago: renueva rowversion.
        Db.Entry(pedido).Property(x => x.FechaActualizacion).IsModified = true;
        pedido.Historial.Add(new HistorialPedido { Fecha = DateTime.UtcNow, Actor = tipoActor, EstadoPedido = pedido.Estado,
            EstadoPago = pedido.Pago.Estado, Descripcion = descripcion });
        Audit.Agregar(actor, "Pedidos web", "Actualizar", $"{pedido.NumeroPedido}: {descripcion}");
    }

    public Task<bool> VencerAsync(int id) => Transaccion(async () =>
    {
        var pedido = await BloquearPedido(id);
        if (pedido.Estado != "Pendiente" || pedido.ReservaHasta > DateTime.UtcNow || pedido.Pago.Estado is not ("Pendiente" or "Rechazado")) return false;
        var sistema = await Db.Usuarios.Where(x => x.NombreUsuario == "_portal_reservas" && !x.Estado && x.Rol != null && x.Rol.Nombre == "Servicio")
            .Select(x => (int?)x.IdUsuario).SingleOrDefaultAsync()
            ?? throw new ReglaNegocioException("Falta la cuenta técnica de reservas. Ejecuta el SQL del portal.");
        await Cancelar(pedido, sistema, "Vencido", "Sistema", "La reserva venció sin pago reportado ni aceptación del vendedor. Stock liberado.");
        return true;
    });
}
