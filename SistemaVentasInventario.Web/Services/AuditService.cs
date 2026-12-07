using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Models;

namespace SistemaVentasInventario.Web.Services;

public class AuditService
{
    private readonly ApplicationDbContext _db;
    private readonly IHttpContextAccessor _http;

    public AuditService(ApplicationDbContext db, IHttpContextAccessor http)
    {
        _db = db;
        _http = http;
    }

    // Agrega la auditoría al MISMO SaveChanges/transacción de la operación.
    public void Agregar(int? idUsuario, string modulo, string accion, string? detalle = null)
    {
        _db.Auditorias.Add(new Auditoria
        {
            IdUsuario = idUsuario,
            Modulo = modulo,
            Accion = accion,
            Detalle = detalle,
            Ip = _http.HttpContext?.Connection.RemoteIpAddress?.ToString(),
            Fecha = DateTime.Now
        });
    }

    // Solo para eventos independientes, como iniciar/cerrar sesión.
    public async Task RegistrarAsync(int? idUsuario, string modulo, string accion, string? detalle = null)
    {
        Agregar(idUsuario, modulo, accion, detalle);
        await _db.SaveChangesAsync();
    }
}
