using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;
using SistemaVentasInventario.Web.Models.Portal;

namespace SistemaVentasInventario.Web.Services.Portal;

public sealed class PortalCuentaService : PortalServiceBase
{
    private readonly PasswordService _password;
    public PortalCuentaService(ApplicationDbContext db, AuditService audit, PasswordService password) : base(db, audit) => _password = password;

    public Task<int> RegistrarAsync(RegistroClienteVM m) => Transaccion(async () =>
    {
        var documento = m.Documento?.Trim();
        if (!string.IsNullOrEmpty(documento) && await Db.Clientes.FromSqlInterpolated(
            $"SELECT * FROM dbo.Clientes WITH (UPDLOCK, HOLDLOCK) WHERE Documento = {documento}").AnyAsync())
            throw new ReglaNegocioException("Ese documento ya está registrado. Solicita al administrador que habilite tu cuenta.");
        var cliente = new Cliente { Nombre = Texto(m.Nombre, 100, "Nombre"), Documento = string.IsNullOrEmpty(documento) ? null : documento,
            Telefono = Texto(m.Telefono, 20, "Teléfono"), Email = Texto(m.Email, 120, "Email"), Estado = true };
        var usuario = await CrearUsuario(m.Usuario, m.Password, cliente.Nombre);
        var cuenta = new CuentaCliente { Usuario = usuario, Cliente = cliente, FechaCreacion = DateTime.UtcNow };
        Db.CuentasCliente.Add(cuenta);
        await Db.SaveChangesAsync();
        Audit.Agregar(usuario.IdUsuario, "Portal", "Registro", "Cuenta de cliente creada.");
        return usuario.IdUsuario;
    });

    public Task<int> VincularAsync(int actor, VincularClienteVM m) => Transaccion(async () =>
    {
        await Personal(actor, true);
        var cliente = await Db.Clientes.FromSqlInterpolated(
            $"SELECT * FROM dbo.Clientes WITH (UPDLOCK, HOLDLOCK) WHERE IdCliente = {m.IdCliente}").SingleOrDefaultAsync();
        if (cliente is null || !cliente.Estado) throw new ReglaNegocioException("El cliente no está disponible.");
        if (await Db.CuentasCliente.AnyAsync(x => x.IdCliente == m.IdCliente))
            throw new ReglaNegocioException("El cliente ya tiene una cuenta.");
        if (string.IsNullOrWhiteSpace(cliente.Telefono) || string.IsNullOrWhiteSpace(cliente.Email))
            throw new ReglaNegocioException("Completa el teléfono y email del cliente en Clientes antes de habilitar su cuenta.");
        var usuario = await CrearUsuario(m.Usuario, m.Password, cliente.Nombre[..Math.Min(100, cliente.Nombre.Length)]);
        Db.CuentasCliente.Add(new CuentaCliente { Usuario = usuario, Cliente = cliente, FechaCreacion = DateTime.UtcNow });
        await Db.SaveChangesAsync();
        Audit.Agregar(actor, "Portal", "Habilitar cuenta", $"Cliente {cliente.IdCliente}; usuario {usuario.IdUsuario}.");
        return usuario.IdUsuario;
    });

    private async Task<Usuario> CrearUsuario(string nombre, string password, string completo)
    {
        nombre = Texto(nombre, 50, "Usuario");
        if (nombre.Length < 3 || !System.Text.RegularExpressions.Regex.IsMatch(nombre, @"\A[A-Za-z0-9._-]+\z"))
            throw new ReglaNegocioException("El usuario debe tener al menos 3 caracteres: letras, números, punto, guion o guion bajo.");
        if (password.Length < 10 || password.Length > 100) throw new ReglaNegocioException("La contraseña debe tener entre 10 y 100 caracteres.");
        if (await Db.Usuarios.AnyAsync(x => x.NombreUsuario == nombre)) throw new ReglaNegocioException("El nombre de usuario no está disponible.");
        var rol = await Db.Roles.SingleOrDefaultAsync(x => x.Nombre == "Cliente")
            ?? throw new ReglaNegocioException("Falta instalar el SQL del portal.");
        var (hash, salt) = _password.HashPassword(password);
        return new Usuario { NombreCompleto = completo, NombreUsuario = nombre, PasswordHash = hash, PasswordSalt = salt,
            IdRol = rol.IdRol, Estado = true, FechaCreacion = DateTime.Now };
    }

    public Task<bool> CambiarPasswordAsync(int usuario, CambiarPasswordVM m) => Transaccion(async () =>
    {
        var cuenta = await CuentaBloqueada(usuario);
        if (!_password.VerifyPassword(m.Actual, cuenta.Usuario.PasswordHash, cuenta.Usuario.PasswordSalt))
            throw new ReglaNegocioException("La contraseña actual es incorrecta.");
        if (m.Nueva.Length < 10 || m.Nueva.Length > 100 || m.Nueva != m.Confirmar)
            throw new ReglaNegocioException("Revisa la nueva contraseña y su confirmación.");
        var (hash, salt) = _password.HashPassword(m.Nueva);
        cuenta.Usuario.PasswordHash = hash; cuenta.Usuario.PasswordSalt = salt;
        Audit.Agregar(usuario, "Portal", "Cambiar contraseña");
        return true;
    });

    public Task<bool> EstadoCuentaAsync(int actor, int usuario, bool activo) => Transaccion(async () =>
    {
        await Personal(actor, true);
        var cuenta = await Db.CuentasCliente.Include(x => x.Usuario).ThenInclude(x => x.Rol)
            .SingleOrDefaultAsync(x => x.IdUsuario == usuario);
        if (cuenta is null || cuenta.Usuario.Rol?.Nombre != "Cliente") throw new ReglaNegocioException("La cuenta no existe.");
        cuenta.Usuario.Estado = activo;
        Audit.Agregar(actor, "Portal", activo ? "Activar cuenta" : "Desactivar cuenta", $"Usuario {usuario}.");
        return true;
    });
}
