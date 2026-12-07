using System.Data;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;

namespace SistemaVentasInventario.Web.Services;

public class InventarioService
{
    private readonly ApplicationDbContext _db;
    private readonly AuditService _audit;

    public InventarioService(ApplicationDbContext db, AuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task RegistrarEntradaAsync(int idProducto, int cantidad, string motivo, int idUsuario)
    {
        if (idProducto <= 0 || cantidad <= 0)
            throw new ReglaNegocioException("Seleccione un producto e ingrese una cantidad mayor que cero.");
        if (string.IsNullOrWhiteSpace(motivo) || motivo.Trim().Length > 250)
            throw new ReglaNegocioException("Ingrese un motivo de hasta 250 caracteres.");

        await using var tx = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            if (!await _db.Usuarios.AnyAsync(x => x.IdUsuario == idUsuario && x.Estado &&
                x.Rol != null && x.Rol.Nombre == "Administrador"))
                throw new ReglaNegocioException("Solo un administrador activo puede registrar entradas.");

            var producto = await _db.Productos.FromSqlInterpolated(
                $"SELECT * FROM dbo.Productos WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = {idProducto}")
                .SingleOrDefaultAsync();
            if (producto is null || !producto.Estado)
                throw new ReglaNegocioException("El producto no existe o está inactivo.");
            if (producto.Stock > int.MaxValue - cantidad)
                throw new ReglaNegocioException("La entrada supera el stock máximo permitido.");

            var anterior = producto.Stock;
            producto.Stock += cantidad;
            _db.MovimientosInventario.Add(new MovimientoInventario
            {
                IdProducto = producto.IdProducto,
                TipoMovimiento = "Entrada",
                Cantidad = cantidad,
                StockAnterior = anterior,
                StockNuevo = producto.Stock,
                Motivo = motivo.Trim(),
                Fecha = DateTime.Now,
                IdUsuario = idUsuario
            });
            _audit.Agregar(idUsuario, "Inventario", "Entrada", $"Producto {idProducto}, cantidad {cantidad}");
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
