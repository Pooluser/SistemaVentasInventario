using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.Portal;
namespace SistemaVentasInventario.Web.Data;

public partial class ApplicationDbContext
{
    public DbSet<CuentaCliente> CuentasCliente => Set<CuentaCliente>();
    public DbSet<CarritoItem> CarritoItems => Set<CarritoItem>();
    public DbSet<PedidoCliente> PedidosCliente => Set<PedidoCliente>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();
    public DbSet<PagoPedido> PagosPedido => Set<PagoPedido>();
    public DbSet<HistorialPedido> HistorialPedidos => Set<HistorialPedido>();

    private static void ConfigurarPortal(ModelBuilder b)
    {
        b.Entity<CuentaCliente>(e => {
            e.ToTable("CuentasCliente", "dbo"); e.HasKey(x => x.IdCuentaCliente);
            e.HasIndex(x => x.IdUsuario).IsUnique(); e.HasIndex(x => x.IdCliente).IsUnique();
            e.Property(x => x.FechaCreacion).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.IdCliente).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<CarritoItem>(e => {
            e.ToTable("CarritoItems", "dbo"); e.HasKey(x => new { x.IdUsuario, x.IdProducto });
            e.Property(x => x.FechaActualizacion).HasColumnType("datetime2(0)");
            e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Producto).WithMany().HasForeignKey(x => x.IdProducto).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<PedidoCliente>(e => {
            e.ToTable("PedidosCliente", "dbo"); e.HasKey(x => x.IdPedido);
            e.HasIndex(x => x.NumeroPedido).IsUnique();
            e.HasIndex(x => new { x.IdUsuario, x.ClaveCheckout }).IsUnique();
            e.HasIndex(x => x.IdVenta).IsUnique().HasFilter("[IdVenta] IS NOT NULL");
            e.HasIndex(x => new { x.Estado, x.ReservaHasta });
            e.HasIndex(x => new { x.IdUsuario, x.Fecha });
            e.Property(x => x.Total).HasPrecision(18, 2); e.Property(x => x.Version).IsRowVersion();
            e.Property(x => x.Fecha).HasColumnType("datetime2(0)");
            e.Property(x => x.FechaActualizacion).HasColumnType("datetime2(0)");
            e.Property(x => x.ReservaHasta).HasColumnType("datetime2(0)");
            e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Cliente>().WithMany().HasForeignKey(x => x.IdCliente).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Venta>().WithMany().HasForeignKey(x => x.IdVenta).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<DetallePedido>(e => {
            e.ToTable("DetallesPedido", "dbo"); e.HasKey(x => x.IdDetallePedido);
            e.HasIndex(x => new { x.IdPedido, x.IdProducto }).IsUnique();
            e.Property(x => x.PrecioUnitario).HasPrecision(18, 2); e.Property(x => x.Subtotal).HasPrecision(18, 2);
            e.HasOne(x => x.Pedido).WithMany(x => x.Detalles).HasForeignKey(x => x.IdPedido).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Producto>().WithMany().HasForeignKey(x => x.IdProducto).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.MovimientoReserva).WithMany().HasForeignKey(x => x.IdMovimientoReserva).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<PagoPedido>(e => {
            e.ToTable("PagosPedido", "dbo"); e.HasKey(x => x.IdPagoPedido);
            e.HasIndex(x => x.IdPedido).IsUnique();
            e.HasIndex(x => new { x.Metodo, x.ReferenciaVerificada }).IsUnique().HasFilter("[ReferenciaVerificada] IS NOT NULL");
            e.Property(x => x.Importe).HasPrecision(18, 2);
            e.Property(x => x.FechaReporte).HasColumnType("datetime2(0)");
            e.Property(x => x.FechaConfirmacion).HasColumnType("datetime2(0)");
            e.Property(x => x.FechaReembolso).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Pedido).WithOne(x => x.Pago).HasForeignKey<PagoPedido>(x => x.IdPedido).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuarioConfirma).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Usuario>().WithMany().HasForeignKey(x => x.IdUsuarioReembolsa).OnDelete(DeleteBehavior.Restrict);
        });
        b.Entity<HistorialPedido>(e => {
            e.ToTable("HistorialPedidos", "dbo"); e.HasKey(x => x.IdHistorialPedido);
            e.HasIndex(x => new { x.IdPedido, x.Fecha });
            e.Property(x => x.Fecha).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Pedido).WithMany(x => x.Historial).HasForeignKey(x => x.IdPedido).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
