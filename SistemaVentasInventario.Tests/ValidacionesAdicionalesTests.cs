using SistemaVentasInventario.Web.Models.ViewModels;
using SistemaVentasInventario.Web.Services;
using Xunit;

namespace SistemaVentasInventario.Tests;

/// <summary>
/// Verifica reglas de validación antes de acceder a la base de datos.
/// </summary>
public class ValidacionesAdicionalesTests
{
    [Fact]
    public async Task Inventario_ProductoSinIdentificador_DebeSerRechazado()
    {
        var servicio = new InventarioService(null!, null!);

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarEntradaAsync(0, 5, "Reposición", 1));
    }

    [Fact]
    public async Task Inventario_ProductoConIdentificadorNegativo_DebeSerRechazado()
    {
        var servicio = new InventarioService(null!, null!);

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarEntradaAsync(-1, 5, "Reposición", 1));
    }

    [Fact]
    public async Task Inventario_MotivoConEspacios_DebeSerRechazado()
    {
        var servicio = new InventarioService(null!, null!);

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarEntradaAsync(1, 5, "   ", 1));
    }

    [Fact]
    public async Task Inventario_MotivoDemasiadoLargo_DebeSerRechazado()
    {
        var servicio = new InventarioService(null!, null!);

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarEntradaAsync(1, 5, new string('A', 251), 1));
    }

    [Fact]
    public async Task Venta_SinProductos_DebeSerRechazada()
    {
        var servicio = new VentaService(null!, null!);
        var venta = new VentaCreateViewModel();

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarAsync(venta, 1));
    }

    [Fact]
    public async Task Venta_ProductoSinIdentificador_DebeSerRechazado()
    {
        var servicio = new VentaService(null!, null!);
        var venta = new VentaCreateViewModel
        {
            Detalles = new() { new VentaItemViewModel { IdProducto = 0, Cantidad = 1 } }
        };

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarAsync(venta, 1));
    }

    [Fact]
    public async Task Venta_CantidadCero_DebeSerRechazada()
    {
        var servicio = new VentaService(null!, null!);
        var venta = new VentaCreateViewModel
        {
            Detalles = new() { new VentaItemViewModel { IdProducto = 1, Cantidad = 0 } }
        };

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarAsync(venta, 1));
    }

    [Fact]
    public async Task Venta_ObservacionMayorA300Caracteres_DebeSerRechazada()
    {
        var servicio = new VentaService(null!, null!);
        var venta = new VentaCreateViewModel
        {
            Observacion = new string('X', 301),
            Detalles = new() { new VentaItemViewModel { IdProducto = 1, Cantidad = 1 } }
        };

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarAsync(venta, 1));
    }

    [Fact]
    public async Task Venta_CantidadesAcumuladasExcesivas_DebenSerRechazadas()
    {
        var servicio = new VentaService(null!, null!);
        var venta = new VentaCreateViewModel
        {
            Detalles = new()
            {
                new VentaItemViewModel { IdProducto = 1, Cantidad = int.MaxValue },
                new VentaItemViewModel { IdProducto = 1, Cantidad = 1 }
            }
        };

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.RegistrarAsync(venta, 1));
    }
}
