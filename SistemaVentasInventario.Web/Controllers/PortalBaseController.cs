using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SistemaVentasInventario.Web.Data;
using SistemaVentasInventario.Web.Services;

namespace SistemaVentasInventario.Web.Controllers;

[AutoValidateAntiforgeryToken]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public abstract class PortalBaseController : Controller
{
    private readonly ILogger _logger;
    protected PortalBaseController(ILogger logger) => _logger = logger;
    protected int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    protected async Task<bool> Intentar(Func<Task> operacion, bool formulario = false)
    {
        try { await operacion(); return true; }
        catch (ReglaNegocioException ex) { Error(ex.Message); }
        catch (Exception ex) when (DatabaseErrors.EsConflicto(ex))
        { _logger.LogWarning(ex, "Conflicto al actualizar el portal."); Error("Los datos cambiaron o ya existe un registro igual. Recarga y revisa antes de intentar otra vez."); }
        catch (Exception ex)
        { _logger.LogError(ex, "No se pudo completar la operación del portal."); Error("No pudimos confirmar la operación. Revisa el historial de pedidos antes de repetirla."); }
        return false;
        void Error(string mensaje) { if (formulario) ModelState.AddModelError("", mensaje); else TempData["Error"] = mensaje; }
    }
}
