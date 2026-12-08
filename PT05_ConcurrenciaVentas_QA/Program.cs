// PT-05 | Prueba de concurrencia de ventas e integridad de inventario.
// IMPORTANTE: este programa INSERTA ventas y movimientos de stock en la BASE QA.
// No utiliza credenciales, no crea cuentas y no modifica bases de produccion.
// Ejecuta VentaService.RegistrarAsync, es una prueba de servicio, NO una prueba HTTP.

using System.Diagnostics;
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
    private const int StockInicial = 10;
    private const int Intentos = 30;
    private const int MaximoSimultaneos = 8;

    public static async Task<int> Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("PT-05 | Ventas concurrentes e integridad de inventario");
        Console.WriteLine("ADVERTENCIA: se CREARAN datos ficticios, ventas y movimientos en la base QA.");

        try
        {
            var cadenaOriginal = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
            if (string.IsNullOrWhiteSpace(cadenaOriginal))
            {
                Console.Error.WriteLine("DETENIDO: falta ConnectionStrings__DefaultConnection en PowerShell.");
                return 2;
            }

            SqlConnectionStringBuilder cs;
            try { cs = new SqlConnectionStringBuilder(cadenaOriginal); }
            catch (ArgumentException)
            {
                Console.Error.WriteLine("DETENIDO: cadena de conexion SQL no valida.");
                return 2;
            }

            if (!string.Equals(cs.InitialCatalog, BasePermitida, StringComparison.OrdinalIgnoreCase)
                || !string.IsNullOrWhiteSpace(cs.AttachDBFilename))
            {
                Console.Error.WriteLine($"DETENIDO: la unica base permitida es {BasePermitida}.");
                return 2;
            }

            cs.MultipleActiveResultSets = false;
            var opciones = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(cs.ConnectionString, o => o.CommandTimeout(60))
                .Options;

            // Segunda comprobacion independiente contra el servidor SQL.
            await using (var conexion = new SqlConnection(cs.ConnectionString))
            {
                await conexion.OpenAsync();
                await using var comando = new SqlCommand("SELECT DB_NAME()", conexion);
                var baseReal = (string?)await comando.ExecuteScalarAsync();
                if (!string.Equals(baseReal, BasePermitida, StringComparison.OrdinalIgnoreCase))
                {
                    Console.Error.WriteLine("DETENIDO: DB_NAME() no coincide con la base de laboratorio.");
                    return 2;
                }
            }

            int idUsuario;
            int idProducto;
            string codigo;

            await using (var db = new ApplicationDbContext(opciones))
            {
                idUsuario = await db.Usuarios.AsNoTracking()
                    .Where(u => u.Estado && u.Rol != null && u.Rol.Nombre == "Administrador")
                    .OrderBy(u => u.IdUsuario).Select(u => u.IdUsuario).FirstOrDefaultAsync();
                if (idUsuario <= 0)
                {
                    Console.Error.WriteLine("DETENIDO: se necesita un administrador activo en la base QA.");
                    return 2;
                }

                var categoria = await db.Categorias.AsNoTracking()
                    .Where(c => c.Nombre == "General" && c.Estado)
                    .OrderBy(c => c.IdCategoria).FirstOrDefaultAsync();
                if (categoria is null)
                {
                    Console.Error.WriteLine("DETENIDO: no existe una categoria General activa. Ejecute antes PT-04.");
                    return 2;
                }

                codigo = "PT05-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
                var producto = new Producto
                {
                    Codigo = codigo,
                    Nombre = "Producto ficticio QA PT05 - concurrencia",
                    IdCategoria = categoria.IdCategoria,
                    PrecioCompra = 8.00m,
                    PrecioVenta = 12.00m,
                    Stock = StockInicial,
                    StockMinimo = 0,
                    Estado = true,
                    FechaCreacion = DateTime.Now
                };

                // Alta del producto y registro del stock inicial de modo atomico.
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
                    Motivo = "PT05: stock inicial de laboratorio",
                    IdUsuario = idUsuario,
                    Fecha = DateTime.Now
                });
                await db.SaveChangesAsync();
                await tx.CommitAsync();
                idProducto = producto.IdProducto;
            }

            Console.WriteLine($"Base verificada: {BasePermitida}");
            Console.WriteLine($"Codigo del producto de prueba: {codigo}");
            Console.WriteLine($"IdProducto: {idProducto}");
            Console.WriteLine($"Stock inicial: {StockInicial}");
            Console.WriteLine($"Intentos de venta: {Intentos}");
            Console.WriteLine($"Maximo de operaciones concurrentes: {MaximoSimultaneos}");
            Console.WriteLine("Ejecutando el servicio real de ventas...");

            using var compuerta = new SemaphoreSlim(MaximoSimultaneos, MaximoSimultaneos);
            var arranque = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            var cronometro = Stopwatch.StartNew();
            var tareas = Enumerable.Range(1, Intentos)
                .Select(i => IntentarVentaAsync(i, opciones, idUsuario, idProducto, codigo, compuerta, arranque.Task))
                .ToArray();
            arranque.SetResult(true);
            var resultados = await Task.WhenAll(tareas);
            cronometro.Stop();

            var correctas = resultados.Where(x => x.Estado == "ACEPTADA").ToList();
            var rechazadas = resultados.Where(x => x.Estado == "SIN_STOCK").ToList();
            var inesperadas = resultados.Where(x => x.Estado == "ERROR").ToList();

            await using var verificacion = new ApplicationDbContext(opciones);
            var final = await verificacion.Productos.AsNoTracking().SingleAsync(p => p.IdProducto == idProducto);
            var detalles = await verificacion.DetallesVenta.AsNoTracking()
                .Where(d => d.IdProducto == idProducto)
                .Select(d => new { d.IdVenta, d.Cantidad, d.Subtotal, Estado = d.Venta!.Estado, d.Venta.Observacion })
                .ToListAsync();
            var salidas = await verificacion.MovimientosInventario.AsNoTracking()
                .Where(m => m.IdProducto == idProducto && m.TipoMovimiento == "Salida")
                .OrderBy(m => m.IdMovimiento).ToListAsync();

            int acumuladoDetalles = detalles.Sum(x => x.Cantidad);
            int acumuladoSalidas = salidas.Sum(x => x.Cantidad);
            int stockEsperadoEnCadena = StockInicial;
            bool cadenaValida = true;
            foreach (var movimiento in salidas)
            {
                if (movimiento.Cantidad != 1 || movimiento.StockAnterior != stockEsperadoEnCadena ||
                    movimiento.StockNuevo != stockEsperadoEnCadena - movimiento.Cantidad)
                    cadenaValida = false;
                stockEsperadoEnCadena = movimiento.StockNuevo;
            }

            var idsReportados = correctas.Select(x => x.IdVenta!.Value).ToHashSet();
            var idsEnSql = detalles.Select(x => x.IdVenta).ToHashSet();
            bool aprobada = correctas.Count == StockInicial
                && rechazadas.Count == Intentos - StockInicial
                && inesperadas.Count == 0
                && final.Stock == 0
                && detalles.Count == StockInicial
                && acumuladoDetalles == StockInicial
                && salidas.Count == StockInicial
                && acumuladoSalidas == StockInicial
                && cadenaValida && stockEsperadoEnCadena == 0
                && idsReportados.SetEquals(idsEnSql)
                && detalles.All(x => x.Estado == "Registrada" && x.Observacion == "PT05-" + codigo)
                && detalles.Sum(x => x.Subtotal) == StockInicial * 12.00m;

            Console.WriteLine();
            Console.WriteLine("========== RESULTADOS PT-05 ==========");
            Console.WriteLine($"Producto PT05: {codigo}");
            Console.WriteLine($"Intentos totales: {resultados.Length}");
            Console.WriteLine($"Ventas aceptadas: {correctas.Count} (esperado: 10)");
            Console.WriteLine($"Rechazos por stock insuficiente: {rechazadas.Count} (esperado: 20)");
            Console.WriteLine($"Errores inesperados: {inesperadas.Count} (esperado: 0)");
            Console.WriteLine($"Stock inicial: {StockInicial}");
            Console.WriteLine($"Stock final: {final.Stock} (esperado: 0)");
            Console.WriteLine($"Detalles de venta guardados: {detalles.Count}");
            Console.WriteLine($"Movimientos de salida guardados: {salidas.Count}");
            Console.WriteLine($"Unidades vendidas segun detalles: {acumuladoDetalles}");
            Console.WriteLine($"Unidades descontadas segun movimientos: {acumuladoSalidas}");
            Console.WriteLine($"Secuencia de stock coherente: {(cadenaValida ? "SI" : "NO")}");
            Console.WriteLine($"Tiempo total: {cronometro.Elapsed.TotalSeconds:F2} s");
            Console.WriteLine($"RESULTADO DE INTEGRIDAD: {(aprobada ? "APROBADO" : "NO APROBADO - REVISAR")}");

            if (inesperadas.Count > 0)
            {
                Console.WriteLine("Primeros errores inesperados (no ocultarlos en el informe):");
                foreach (var e in inesperadas.Take(5))
                    Console.WriteLine($"  Intento {e.Numero}: {e.Detalle}");
            }
            Console.WriteLine("=======================================");
            return aprobada ? 0 : 1;
        }
        catch (Exception e)
        {
            Console.Error.WriteLine("PT-05 no pudo completarse. Tipo de error: " + e.GetType().Name);
            Console.Error.WriteLine("Detalle: " + e.Message);
            return 2;
        }
    }

    private static async Task<Resultado> IntentarVentaAsync(
        int numero,
        DbContextOptions<ApplicationDbContext> opciones,
        int idUsuario,
        int idProducto,
        string codigo,
        SemaphoreSlim compuerta,
        Task arranque)
    {
        await compuerta.WaitAsync();
        try
        {
            await arranque;
            var reloj = Stopwatch.StartNew();
            try
            {
                // Cada venta tiene su propio DbContext y su propia transaccion SQL.
                await using var db = new ApplicationDbContext(opciones);
                var auditoria = new AuditService(db, new HttpContextAccessor());
                var servicio = new VentaService(db, auditoria);
                var solicitud = new VentaCreateViewModel
                {
                    Observacion = "PT05-" + codigo,
                    Detalles = new List<VentaItemViewModel>
                    {
                        new VentaItemViewModel { IdProducto = idProducto, Cantidad = 1 }
                    }
                };
                int idVenta = await servicio.RegistrarAsync(solicitud, idUsuario);
                return new Resultado(numero, "ACEPTADA", idVenta, "", reloj.Elapsed.TotalMilliseconds);
            }
            catch (ReglaNegocioException ex) when (ex.Message.StartsWith("Stock insuficiente", StringComparison.OrdinalIgnoreCase))
            {
                return new Resultado(numero, "SIN_STOCK", null, "Stock agotado segun regla de negocio", reloj.Elapsed.TotalMilliseconds);
            }
            catch (Exception ex)
            {
                return new Resultado(numero, "ERROR", null, ex.GetType().Name + ": " + ex.Message, reloj.Elapsed.TotalMilliseconds);
            }
        }
        finally { compuerta.Release(); }
    }

    private sealed record Resultado(int Numero, string Estado, int? IdVenta, string Detalle, double DuracionMs);
}
