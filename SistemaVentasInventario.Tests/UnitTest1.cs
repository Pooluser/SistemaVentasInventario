
using Xunit;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Tests
{
    public class PasswordServiceTests
    {
        [Fact]
        public void PasswordCorrecta_DebeSerAceptada()
        {
            // Preparación
            var servicio = new PasswordService();
            string password = "PruebaSegura123!";

            // Ejecución
            var (hash, salt) = servicio.HashPassword(password);
            bool resultado = servicio.VerifyPassword(password, hash, salt);

            // Verificación
            Assert.True(resultado);
        }

        [Fact]
        public void PasswordIncorrecta_DebeSerRechazada()
        {
            // Preparación
            var servicio = new PasswordService();
            string password = "PruebaSegura123!";

            // Ejecución
            var (hash, salt) = servicio.HashPassword(password);
            bool resultado = servicio.VerifyPassword("ClaveIncorrecta456!", hash, salt);

            // Verificación
            Assert.False(resultado);
        }
        [Fact]
        public void SaltInvalido_DebeSerRechazado()
        {
            // Preparación
            var servicio = new PasswordService();
            string password = "PruebaSegura123!";

            // Generamos un hash válido
            var (hash, salt) = servicio.HashPassword(password);

            // Simulamos un salt dañado
            string saltInvalido = "salt-invalido!";

            // Ejecución
            bool resultado = servicio.VerifyPassword(
                password, hash, saltInvalido);

            // Verificación
            Assert.False(resultado);
        }
        [Fact]
        public void MismaPassword_DebeGenerarHashesDiferentes()
        {
            // Preparación
            var servicio = new PasswordService();
            string password = "PruebaSegura123!";

            // Ejecución
            var (hash1, salt1) = servicio.HashPassword(password);
            var (hash2, salt2) = servicio.HashPassword(password);

            // Verificación
            Assert.NotEqual(salt1, salt2);
            Assert.NotEqual(hash1, hash2);

            // Ambos hashes deben validar la contraseña original
            Assert.True(servicio.VerifyPassword(password, hash1, salt1));
            Assert.True(servicio.VerifyPassword(password, hash2, salt2));
        }
    }
}
