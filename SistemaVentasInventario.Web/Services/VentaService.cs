using System.Data;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.ViewModels;

namespace SistemaVentasInventario.Web.Services;

public class VentaService
{
    private const decimal MaximoImporteSql = 9999999999999999.99m;
    private readonly ApplicationDbContext _db;
    private readonly AuditService _audit;

    public VentaService(ApplicationDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<int> RegistrarAsync(VentaCreateViewModel model, int idUsuario)
    {
        if (model.Detalles is null || model.Detalles.Count == 0)
            throw new ReglaNegocioException("Agregue al menos un producto a la venta.");
        if (model.Detalles.Any(x => x is null || x.IdProducto <= 0 || x.Cantidad <= 0))
            throw new ReglaNegocioException("Todas las filas deben tener un producto y una cantidad mayor que cero.");
        if (model.Observacion?.Length > 300)
            throw new ReglaNegocioException("La observación admite como máximo 300 caracteres.");

        var items = new List<VentaItemViewModel>();
        foreach (var grupo in model.Detalles.GroupBy(x => x.IdProducto).OrderBy(x => x.Key))
        {
            var cantidad = grupo.Sum(x => (long)x.Cantidad);
            if (cantidad > int.MaxValue)
                throw new ReglaNegocioException("La cantidad acumulada de un producto supera el máximo permitido.");
            items.Add(new VentaItemViewModel { IdProducto = grupo.Key, Cantidad = (int)cantidad });
        }

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            if (!await _db.Usuarios.AnyAsync(x => x.IdUsuario == idUsuario && x.Estado && x.Rol != null && (x.Rol.Nombre == "Administrador" || x.Rol.Nombre == "Vendedor")))
                throw new ReglaNegocioException("El usuario ya no está activo. Inicie sesión nuevamente.");
            if (model.IdCliente.HasValue &&
                !await _db.Clientes.AnyAsync(x => x.IdCliente == model.IdCliente.Value && x.Estado))
                throw new ReglaNegocioException("El cliente seleccionado no está disponible.");

            var productos = new Dictionary<int, Producto>();
            decimal total = 0;
            // Todas las operaciones de stock toman los bloqueos en orden de IdProducto.
            foreach (var item in items)
            {
                var producto = await _db.Productos.FromSqlInterpolated(
                    $"SELECT * FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = {item.IdProducto}")
                    .SingleOrDefaultAsync();
                if (producto is null || !producto.Estado)
                    throw new ReglaNegocioException("Uno o más productos ya no están disponibles.");
                if (producto.Stock < item.Cantidad)
                    throw new ReglaNegocioException($"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}.");
                if (producto.PrecioVenta <= 0)
                    throw new ReglaNegocioException($"El producto {producto.Nombre} no tiene un precio de venta válido.");

                var subtotal = producto.PrecioVenta * item.Cantidad;
                if (subtotal > MaximoImporteSql || total > MaximoImporteSql - subtotal)
                    throw new ReglaNegocioException("El total de la venta supera el importe máximo admitido por la base de datos.");
                total += subtotal;
                productos.Add(producto.IdProducto, producto);
            }

            // Se valida toda la venta antes de insertar o descontar existencias.
            var fecha = DateTime.Now;
            var venta = new Venta
            {
                NumeroVenta = "TMP-" + Guid.NewGuid().ToString("N")[..20],
                Fecha = fecha,
                IdCliente = model.IdCliente,
                IdUsuario = idUsuario,
                Estado = "Registrada",
                Observacion = string.IsNullOrWhiteSpace(model.Observacion) ? null : model.Observacion.Trim(),
                Total = total
            };
            _db.Ventas.Add(venta);
            await _db.SaveChangesAsync();

            venta.NumeroVenta = $"V-{fecha:yyyy}-{venta.IdVenta:D6}";
            foreach (var item in items)
            {
                var producto = productos[item.IdProducto];
                var anterior = producto.Stock;
                producto.Stock -= item.Cantidad;
                _db.DetallesVenta.Add(new DetalleVenta
                {
                    IdVenta = venta.IdVenta,
                    IdProducto = producto.IdProducto,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.PrecioVenta,
                    Subtotal = producto.PrecioVenta * item.Cantidad
                });
                _db.MovimientosInventario.Add(new MovimientoInventario
                {
                    IdProducto = producto.IdProducto,
                    TipoMovimiento = "Salida",
                    Cantidad = item.Cantidad,
                    StockAnterior = anterior,
                    StockNuevo = producto.Stock,
                    Motivo = $"Venta {venta.NumeroVenta}",
                    Fecha = fecha,
                    IdUsuario = idUsuario,
                    IdVenta = venta.IdVenta
                });
            }

            _audit.Agregar(idUsuario, "Ventas", "Registrar", venta.NumeroVenta);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
            return venta.IdVenta;
        }
        catch
        {
            // Dispose de la transacción revierte lo no confirmado. No reutilizar entidades fallidas.
            _db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task AnularAsync(int idVenta, int idUsuario)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            if (!await _db.Usuarios.AnyAsync(x => x.IdUsuario == idUsuario && x.Estado &&
                x.Rol != null && x.Rol.Nombre == "Administrador"))
                throw new ReglaNegocioException("Solo un administrador activo puede anular ventas.");

            if (await _db.PedidosCliente.AnyAsync(x => x.IdVenta == idVenta))
                throw new ReglaNegocioException("Esta venta pertenece a un pedido web. Cancélelo desde Pedidos web para conservar la coherencia del pago y del inventario.");

            // Bloquear primero la venta evita que dos anulaciones repongan el mismo stock.
            var venta = await _db.Ventas.FromSqlInterpolated(
                $"SELECT * FROM dbo.Ventas WITH (UPDLOCK, HOLDLOCK) WHERE IdVenta = {idVenta}")
                .SingleOrDefaultAsync();
            if (venta is null) throw new ReglaNegocioException("La venta no existe.");
            if (venta.Estado != "Registrada")
                throw new ReglaNegocioException("La venta ya fue anulada o no se puede anular.");

            var detalles = await _db.DetallesVenta.AsNoTracking()
                .Where(x => x.IdVenta == idVenta).ToListAsync();
            if (detalles.Count == 0 || detalles.Any(x => x.Cantidad <= 0))
                throw new ReglaNegocioException("La venta tiene detalles inconsistentes. Revísela antes de anularla.");

            var fecha = DateTime.Now;
            foreach (var grupo in detalles.GroupBy(x => x.IdProducto).OrderBy(x => x.Key))
            {
                var cantidad = grupo.Sum(x => (long)x.Cantidad);
                var producto = await _db.Productos.FromSqlInterpolated(
                    $"SELECT * FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = {grupo.Key}")
                    .SingleOrDefaultAsync();
                if (producto is null)
                    throw new ReglaNegocioException("Un producto de la venta ya no existe.");
                if (cantidad > int.MaxValue || producto.Stock > int.MaxValue - cantidad)
                    throw new ReglaNegocioException($"La reposición de {producto.Nombre} supera el stock máximo permitido.");

                var anterior = producto.Stock;
                producto.Stock += (int)cantidad;
                _db.MovimientosInventario.Add(new MovimientoInventario
                {
                    IdProducto = producto.IdProducto,
                    TipoMovimiento = "Entrada",
                    Cantidad = (int)cantidad,
                    StockAnterior = anterior,
                    StockNuevo = producto.Stock,
                    Motivo = $"Anulación {venta.NumeroVenta}",
                    Fecha = fecha,
                    IdUsuario = idUsuario,
                    IdVenta = venta.IdVenta
                });
            }

            venta.Estado = "Anulada";
            _audit.Agregar(idUsuario, "Ventas", "Anular", venta.NumeroVenta);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            _db.ChangeTracker.Clear();
            throw;
        }
    }
}
