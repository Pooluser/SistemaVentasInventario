using System.Data;
using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models.Portal;

namespace SistemaVentasInventario.Web.Services.Portal;

public abstract class PortalServiceBase
{
    protected readonly ApplicationDbContext Db;
    protected readonly AuditService Audit;
    protected PortalServiceBase(ApplicationDbContext db, AuditService audit) { Db = db; Audit = audit; }

    protected async Task<T> Transaccion<T>(Func<Task<T>> operacion)
    {
        await using var tx = await Db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        try
        {
            var resultado = await operacion();
            await Db.SaveChangesAsync();
            await tx.CommitAsync();
            return resultado;
        }
        catch { Db.ChangeTracker.Clear(); throw; }
    }

    protected async Task<CuentaCliente> CuentaBloqueada(int usuario)
    {
        // Fila estable que serializa carrito/checkout de una misma cuenta.
        var cuenta = await Db.CuentasCliente.FromSqlInterpolated(
            $"SELECT * FROM dbo.CuentasCliente WITH (UPDLOCK, HOLDLOCK) WHERE IdUsuario = {usuario}")
            .Include(x => x.Usuario).ThenInclude(x => x.Rol).Include(x => x.Cliente).SingleOrDefaultAsync();
        if (cuenta is null || !cuenta.Usuario.Estado || cuenta.Usuario.Rol?.Nombre != "Cliente" || !cuenta.Cliente.Estado)
            throw new ReglaNegocioException("La cuenta de cliente no está disponible. Contacta al vendedor.");
        return cuenta;
    }

    protected async Task<bool> Personal(int usuario, bool soloAdmin = false)
    {
        var rol = await Db.Usuarios.Where(x => x.IdUsuario == usuario && x.Estado)
            .Select(x => x.Rol == null ? "" : x.Rol.Nombre).SingleOrDefaultAsync();
        if (rol != "Administrador" && (soloAdmin || rol != "Vendedor"))
            throw new ReglaNegocioException("Tu cuenta no tiene permiso para esta operación.");
        return rol == "Administrador";
    }

    protected static string Texto(string? valor, int maximo, string campo)
    {
        var texto = valor?.Trim() ?? "";
        if (texto.Length == 0 || texto.Length > maximo)
            throw new ReglaNegocioException($"{campo}: ingresa entre 1 y {maximo} caracteres.");
        return texto;
    }
}
