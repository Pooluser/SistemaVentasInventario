
using Xunit;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Tests
{
    public class InventarioServiceTests
    {
        [Fact]
        public async Task EntradaCantidadCero_DebeSerRechazada()
        {
            // Preparación
            // La validación ocurre antes de acceder a la BD.
            var servicio = new InventarioService(null!, null!);

            int idProducto = 1;
            int cantidad = 0;
            string motivo = "Reposición de prueba";
            int idUsuario = 1;

            // Ejecución y verificación
            await Assert.ThrowsAsync<ReglaNegocioException>(
                () => servicio.RegistrarEntradaAsync(
                    idProducto,
                    cantidad,
                    motivo,
                    idUsuario
                )
            );
        }

        [Fact]
        public async Task EntradaCantidadNegativa_DebeSerRechazada()
        {
            // Preparación
            var servicio = new InventarioService(null!, null!);

            int idProducto = 1;
            int cantidad = -5;
            string motivo = "Reposición de prueba";
            int idUsuario = 1;

            // Ejecución
            var excepcion = await Assert.ThrowsAsync<ReglaNegocioException>(
                () => servicio.RegistrarEntradaAsync(
                    idProducto,
                    cantidad,
                    motivo,
                    idUsuario
                )
            );

            // Verificación
            Assert.Contains("cantidad mayor que cero", excepcion.Message);
        }

        [Fact]
        public async Task EntradaSinMotivo_DebeSerRechazada()
        {
            // Preparación
            var servicio = new InventarioService(null!, null!);

            int idProducto = 1;
            int cantidad = 5;
            string motivo = "";
            int idUsuario = 1;

            // Ejecución
            var excepcion = await Assert.ThrowsAsync<ReglaNegocioException>(
                () => servicio.RegistrarEntradaAsync(
                    idProducto,
                    cantidad,
                    motivo,
                    idUsuario
                )
            );

            // Verificación
            Assert.Contains("Ingrese un motivo", excepcion.Message);
        }

    }
}

