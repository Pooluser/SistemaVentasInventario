// PT-07 | Anulacion de venta, reposicion de stock y rechazo de doble anulacion.
// Prueba de servicios reales en base QA; NO es una prueba HTTP.
// Inserta un producto ficticio, una venta, 3 movimientos y registros de auditoria.
// No utiliza contrasenas ni modifica las bases de datos originales.

using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.ViewModels;
using SistemaVentasInventario.Web.Services;

internal static class Program
{
    private const string BasePermitida = "SistemaVentasDB_InstalacionQA";
    private const int StockInicial = 7;
    private const int UnidadesVenta = 3;
    private const decimal PrecioUnitario = 12.00m;
    private static int _aprobadas;

    private static void Verificar(string etiqueta, bool condicion, string detalle)
    {
        Console.WriteLine($"{etiqueta}  {(condicion ? "APROBADO" : "NO APROBADO")}  {detalle}");
        if (!condicion) throw new InvalidOperationException($"Fallo en {etiqueta}: {detalle}");
        _aprobadas++;
    }

    private static async Task Anular(int idVenta, int idUsuario, DbContextOptions<ApplicationDbContext> opciones)
    {
        await using var db = new ApplicationDbContext(opciones);
        var auditoria = new AuditService(db, new HttpContextAccessor());
        await new VentaService(db, auditoria).AnularAsync(idVenta, idUsuario);
    }

    private static async Task<bool> AnulacionRechazadaPorRegla(
        int idVenta, int idUsuario, DbContextOptions<ApplicationDbContext> opciones,
        string fragmentoEsperado)
    {
        try
        {
            await Anular(idVenta, idUsuario, opciones);
            return false; // La operacion NO debe ser aceptada.
        }
        catch (ReglaNegocioException ex)
        {
            return ex.Message.Contains(fragmentoEsperado, StringComparison.OrdinalIgnoreCase);
        }
    }

    public static async Task<int> Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("PT-07 | Anulacion de ventas, autorizacion y recuperacion de inventario");
        Console.WriteLine("ADVERTENCIA: crea datos ficticios y una venta en la BASE QA.");

        try
        {
            var cadenaOriginal = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
            if (string.IsNullOrWhiteSpace(cadenaOriginal))
            {
                Console.Error.WriteLine("DETENIDO: falta ConnectionStrings__DefaultConnection.");
                return 2;
            }

            SqlConnectionStringBuilder cs;
            try { cs = new SqlConnectionStringBuilder(cadenaOriginal); }
            catch (ArgumentException)
            {
                Console.Error.WriteLine("DETENIDO: cadena de conexion SQL invalida.");
                return 2;
            }

            if (!string.Equals(cs.InitialCatalog, BasePermitida, StringComparison.OrdinalIgnoreCase)
                || !string.IsNullOrWhiteSpace(cs.AttachDBFilename))
            {
                Console.Error.WriteLine($"DETENIDO: solo se permite la base {BasePermitida}.");
                return 2;
            }

            cs.MultipleActiveResultSets = false;
            await using (var conexion = new SqlConnection(cs.ConnectionString))
            {
                await conexion.OpenAsync();
                await using var comando = new SqlCommand("SELECT DB_NAME()", conexion);
                var baseReal = (string?)await comando.ExecuteScalarAsync();
                if (!string.Equals(baseReal, BasePermitida, StringComparison.OrdinalIgnoreCase))
                {
                    Console.Error.WriteLine("DETENIDO: DB_NAME() no coincide con la base QA.");
                    return 2;
                }
            }

            var opciones = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(cs.ConnectionString, o => o.CommandTimeout(60)).Options;
            int idAdministrador;
            int idVendedor;
            int idProducto;
            string codigo;

            await using (var db = new ApplicationDbContext(opciones))
            {
                idAdministrador = await db.Usuarios.AsNoTracking()
                    .Where(u => u.Estado && u.Rol != null && u.Rol.Nombre == "Administrador")
                    .OrderBy(u => u.IdUsuario).Select(u => u.IdUsuario).FirstOrDefaultAsync();
                idVendedor = await db.Usuarios.AsNoTracking()
                    .Where(u => u.Estado && u.Rol != null && u.Rol.Nombre == "Vendedor"
                        && u.NombreUsuario == "vendedor_qa06")
                    .Select(u => u.IdUsuario).FirstOrDefaultAsync();
                if (idAdministrador <= 0 || idVendedor <= 0)
                {
                    Console.Error.WriteLine("DETENIDO: se necesita un Administrador activo y vendedor_qa06 activo en QA.");
                    return 2;
                }
                var categoria = await db.Categorias.AsNoTracking()
                    .Where(c => c.Nombre == "General" && c.Estado)
                    .OrderBy(c => c.IdCategoria).FirstOrDefaultAsync();
                if (categoria is null)
                {
                    Console.Error.WriteLine("DETENIDO: categoria General no disponible. Revise PT-04.");
                    return 2;
                }

                codigo = "PT07-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
                var producto = new Producto
                {
                    Codigo = codigo,
                    Nombre = "Producto ficticio QA PT07 - anulacion",
                    IdCategoria = categoria.IdCategoria,
                    PrecioCompra = 8.00m,
                    PrecioVenta = PrecioUnitario,
                    Stock = StockInicial,
                    StockMinimo = 0,
                    Estado = true,
                    FechaCreacion = DateTime.Now
                };

                // Se crea el producto y su movimiento de alta en una transaccion.
                await using var tx = await db.Database.BeginTransactionAsync();
                db.Productos.Add(producto);
                await db.SaveChangesAsync();
                db.MovimientosInventario.Add(new MovimientoInventario
                {
                    IdProducto = producto.IdProducto,
                    TipoMovimiento = "Entrada",
                    Cantidad = StockInicial,
                    StockAnterior = 0,
                    StockNuevo = StockInicial,
                    Motivo = "PT07: alta de stock de laboratorio",
                    IdUsuario = idAdministrador,
                    Fecha = DateTime.Now
                });
                await db.SaveChangesAsync();
                await tx.CommitAsync();
                idProducto = producto.IdProducto;
            }

            Console.WriteLine($"Base verificada: {BasePermitida}");
            Console.WriteLine($"Codigo del producto: {codigo}");
            Console.WriteLine($"IdProducto: {idProducto}");
            Console.WriteLine("Stock inicial: 7 | Unidades que venderemos: 3");
            Verificar("PT07-01", true, "Base QA y usuarios con roles verificados");

            await using (var db = new ApplicationDbContext(opciones))
            {
                var p = await db.Productos.AsNoTracking().SingleAsync(x => x.IdProducto == idProducto);
                var entrada = await db.MovimientosInventario.AsNoTracking()
                    .Where(m => m.IdProducto == idProducto).ToListAsync();
                Verificar("PT07-02", p.Stock == StockInicial && entrada.Count == 1
                    && entrada[0].TipoMovimiento == "Entrada"
                    && entrada[0].Cantidad == StockInicial && entrada[0].StockAnterior == 0
                    && entrada[0].StockNuevo == StockInicial,
                    "Producto ficticio y stock inicial guardados correctamente");
            }

            int idVenta;
            await using (var db = new ApplicationDbContext(opciones))
            {
                var auditoria = new AuditService(db, new HttpContextAccessor());
                var servicio = new VentaService(db, auditoria);
                var solicitud = new VentaCreateViewModel
                {
                    Observacion = "PT07-" + codigo,
                    Detalles = new List<VentaItemViewModel>
                    {
                        new VentaItemViewModel { IdProducto = idProducto, Cantidad = UnidadesVenta }
                    }
                };
                idVenta = await servicio.RegistrarAsync(solicitud, idVendedor);
            }
            Console.WriteLine($"IdVenta creada: {idVenta}");

            await using (var db = new ApplicationDbContext(opciones))
            {
                var stock = await db.Productos.AsNoTracking()
                    .Where(x => x.IdProducto == idProducto).Select(x => x.Stock).SingleAsync();
                var venta = await db.Ventas.AsNoTracking().SingleAsync(v => v.IdVenta == idVenta);
                var detalles = await db.DetallesVenta.AsNoTracking()
                    .Where(d => d.IdVenta == idVenta).ToListAsync();
                var salidas = await db.MovimientosInventario.AsNoTracking()
                    .Where(m => m.IdProducto == idProducto && m.TipoMovimiento == "Salida").ToListAsync();
                Verificar("PT07-03", stock == StockInicial - UnidadesVenta
                    && venta.Estado == "Registrada" && venta.IdUsuario == idVendedor
                    && venta.Total == UnidadesVenta * PrecioUnitario
                    && detalles.Count == 1 && detalles[0].Cantidad == UnidadesVenta
                    && salidas.Count == 1 && salidas[0].Cantidad == UnidadesVenta
                    && salidas[0].StockAnterior == StockInicial
                    && salidas[0].StockNuevo == StockInicial - UnidadesVenta,
                    "Venta de 3 unidades registrada; stock bajo de 7 a 4");
            }

            var rechazoVendedor = await AnulacionRechazadaPorRegla(idVenta, idVendedor, opciones,
                "Solo un administrador activo");
            await using (var db = new ApplicationDbContext(opciones))
            {
                var stock = await db.Productos.AsNoTracking()
                    .Where(x => x.IdProducto == idProducto).Select(x => x.Stock).SingleAsync();
                var estado = await db.Ventas.AsNoTracking()
                    .Where(v => v.IdVenta == idVenta).Select(v => v.Estado).SingleAsync();
                var movimientos = await db.MovimientosInventario.AsNoTracking()
                    .CountAsync(m => m.IdProducto == idProducto);
                Verificar("PT07-04", rechazoVendedor && stock == 4
                    && estado == "Registrada" && movimientos == 2,
                    "Vendedor no puede anular; venta y stock permanecen intactos");
            }

            await Anular(idVenta, idAdministrador, opciones);
            await using (var db = new ApplicationDbContext(opciones))
            {
                var stock = await db.Productos.AsNoTracking()
                    .Where(p => p.IdProducto == idProducto).Select(p => p.Stock).SingleAsync();
                var estado = await db.Ventas.AsNoTracking()
                    .Where(v => v.IdVenta == idVenta).Select(v => v.Estado).SingleAsync();
                var entradasPorAnulacion = await db.MovimientosInventario.AsNoTracking()
                    .Where(m => m.IdProducto == idProducto && m.IdVenta == idVenta
                        && m.TipoMovimiento == "Entrada").ToListAsync();
                Verificar("PT07-05", stock == StockInicial && estado == "Anulada"
                    && entradasPorAnulacion.Count == 1
                    && entradasPorAnulacion[0].Cantidad == UnidadesVenta
                    && entradasPorAnulacion[0].StockAnterior == 4
                    && entradasPorAnulacion[0].StockNuevo == StockInicial,
                    "Administrador anulo venta y restauro de 4 a 7 unidades");
            }

            var rechazoDuplicado = await AnulacionRechazadaPorRegla(idVenta, idAdministrador,
                opciones, "ya fue anulada");
            await using (var db = new ApplicationDbContext(opciones))
            {
                var stock = await db.Productos.AsNoTracking()
                    .Where(p => p.IdProducto == idProducto).Select(p => p.Stock).SingleAsync();
                var movimientos = await db.MovimientosInventario.AsNoTracking()
                    .CountAsync(m => m.IdProducto == idProducto);
                var estado = await db.Ventas.AsNoTracking()
                    .Where(v => v.IdVenta == idVenta).Select(v => v.Estado).SingleAsync();
                Verificar("PT07-06", rechazoDuplicado && stock == StockInicial
                    && movimientos == 3 && estado == "Anulada",
                    "Segunda anulacion rechazada; no se duplico el stock");
            }

            await using (var db = new ApplicationDbContext(opciones))
            {
                var venta = await db.Ventas.AsNoTracking().SingleAsync(v => v.IdVenta == idVenta);
                var detalles = await db.DetallesVenta.AsNoTracking()
                    .Where(d => d.IdVenta == idVenta).ToListAsync();
                var movimientos = await db.MovimientosInventario.AsNoTracking()
                    .Where(m => m.IdProducto == idProducto).OrderBy(m => m.IdMovimiento).ToListAsync();
                var auditorias = await db.Auditorias.AsNoTracking()
                    .Where(a => a.Modulo == "Ventas" && a.Detalle == venta.NumeroVenta).ToListAsync();
                bool secuencia = movimientos.Count == 3
                    && movimientos[0].TipoMovimiento == "Entrada"
                    && movimientos[0].StockAnterior == 0 && movimientos[0].StockNuevo == 7
                    && movimientos[1].TipoMovimiento == "Salida"
                    && movimientos[1].IdVenta == idVenta
                    && movimientos[1].StockAnterior == 7 && movimientos[1].StockNuevo == 4
                    && movimientos[2].TipoMovimiento == "Entrada"
                    && movimientos[2].IdVenta == idVenta
                    && movimientos[2].StockAnterior == 4 && movimientos[2].StockNuevo == 7;
                bool integridad = venta.Estado == "Anulada"
                    && venta.Total == UnidadesVenta * PrecioUnitario
                    && detalles.Count == 1 && detalles[0].IdProducto == idProducto
                    && detalles[0].Cantidad == UnidadesVenta
                    && detalles[0].Subtotal == UnidadesVenta * PrecioUnitario
                    && secuencia
                    && auditorias.Count(a => a.Accion == "Registrar") == 1
                    && auditorias.Count(a => a.Accion == "Anular") == 1;
                Verificar("PT07-07", integridad,
                    "Detalle, movimientos 0->7->4->7 y auditoria coherentes");
                Console.WriteLine();
                Console.WriteLine("========== RESULTADOS PT-07 ==========");
                Console.WriteLine($"Producto: {codigo} | IdProducto: {idProducto} | IdVenta: {idVenta}");
                Console.WriteLine("Stock: 7 inicial -> 4 tras venta -> 7 tras anulacion");
                Console.WriteLine($"Estado final de venta: {venta.Estado}");
                Console.WriteLine($"Movimientos guardados: {movimientos.Count} (1 alta, 1 salida, 1 reposicion)");
                Console.WriteLine($"Auditorias de venta: {auditorias.Count}");
                Console.WriteLine($"Casos aprobados: {_aprobadas}/7");
                Console.WriteLine("RESULTADO DE INTEGRIDAD PT-07: APROBADO");
                Console.WriteLine("======================================");
            }
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("PT-07 DETENIDA / NO APROBADA: " + ex.GetType().Name);
            Console.Error.WriteLine("Detalle: " + ex.Message);
            Console.Error.WriteLine($"Casos aprobados antes del error: {_aprobadas}/7");
            Console.Error.WriteLine("NO repita la ejecucion hasta revisar el resultado y los datos guardados.");
            return 1;
        }
    }
}
