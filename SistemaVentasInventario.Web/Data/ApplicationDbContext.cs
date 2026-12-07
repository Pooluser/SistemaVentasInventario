using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Models;

namespace SistemaVentasInventario.Web.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
    public DbSet<MovimientoInventario> MovimientosInventario => Set<MovimientoInventario>();
    public DbSet<Auditoria> Auditorias => Set<Auditoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigurarPortal(modelBuilder);

        modelBuilder.Entity<Rol>(e =>
        {
            e.ToTable("Roles", "dbo");
            e.HasKey(x => x.IdRol);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios", "dbo");
            e.HasKey(x => x.IdUsuario);
            e.HasIndex(x => x.NombreUsuario).IsUnique();
            e.Property(x => x.FechaCreacion).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Rol).WithMany(x => x.Usuarios)
                .HasForeignKey(x => x.IdRol).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.ToTable("Categorias", "dbo");
            e.HasKey(x => x.IdCategoria);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<Producto>(e =>
        {
            e.ToTable("Productos", "dbo");
            e.HasKey(x => x.IdProducto);
            e.HasIndex(x => x.Codigo).IsUnique();
            e.Property(x => x.PrecioCompra).HasPrecision(18, 2);
            e.Property(x => x.PrecioVenta).HasPrecision(18, 2);
            e.Property(x => x.FechaCreacion).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Categoria).WithMany(x => x.Productos)
                .HasForeignKey(x => x.IdCategoria).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes", "dbo");
            e.HasKey(x => x.IdCliente);
        });

        modelBuilder.Entity<Venta>(e =>
        {
            e.ToTable("Ventas", "dbo");
            e.HasKey(x => x.IdVenta);
            e.HasIndex(x => x.NumeroVenta).IsUnique();
            e.Property(x => x.Total).HasPrecision(18, 2);
            e.Property(x => x.Fecha).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Cliente).WithMany(x => x.Ventas)
                .HasForeignKey(x => x.IdCliente).OnDelete(DeleteBehavior.SetNull);
            e.HasOne(x => x.Usuario).WithMany(x => x.Ventas)
                .HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DetalleVenta>(e =>
        {
            e.ToTable("DetallesVenta", "dbo");
            e.HasKey(x => x.IdDetalleVenta);
            e.Property(x => x.PrecioUnitario).HasPrecision(18, 2);
            e.Property(x => x.Subtotal).HasPrecision(18, 2);
            // La colección real de Venta se llama Detalles.
            e.HasOne(x => x.Venta).WithMany(x => x.Detalles)
                .HasForeignKey(x => x.IdVenta).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Producto).WithMany(x => x.DetallesVenta)
                .HasForeignKey(x => x.IdProducto).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MovimientoInventario>(e =>
        {
            e.ToTable("MovimientosInventario", "dbo");
            e.HasKey(x => x.IdMovimiento);
            e.Property(x => x.Fecha).HasColumnType("datetime2(0)");
            // Producto tiene Movimientos; Usuario no tiene colección inversa.
            e.HasOne(x => x.Producto).WithMany(x => x.Movimientos)
                .HasForeignKey(x => x.IdProducto).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Usuario).WithMany()
                .HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Venta).WithMany()
                .HasForeignKey(x => x.IdVenta).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Auditoria>(e =>
        {
            e.ToTable("Auditorias", "dbo");
            e.HasKey(x => x.IdAuditoria);
            e.Property(x => x.Fecha).HasColumnType("datetime2(0)");
            e.HasOne(x => x.Usuario).WithMany()
                .HasForeignKey(x => x.IdUsuario).OnDelete(DeleteBehavior.SetNull);
        });
    }
}
