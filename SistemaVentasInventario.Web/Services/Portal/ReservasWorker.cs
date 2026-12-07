using Microsoft.EntityFrameworkCore;
using SistemaVentasInventario.Web.Data;

namespace SistemaVentasInventario.Web.Services.Portal;

public sealed class ReservasWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<ReservasWorker> _logger;
    public ReservasWorker(IServiceScopeFactory scopes, ILogger<ReservasWorker> logger) { _scopes = scopes; _logger = logger; }
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Evita bloquear el arranque; retoma reservas vencidas después de reiniciar.
        await Task.Yield();
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(2));
        do
        {
            try
            {
                List<int> ids;
                using (var scope = _scopes.CreateScope())
                {
                    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                    ids = await db.PedidosCliente.AsNoTracking().Where(x => x.Estado == "Pendiente" && x.ReservaHasta <= DateTime.UtcNow &&
                        (x.Pago.Estado == "Pendiente" || x.Pago.Estado == "Rechazado"))
                        .OrderBy(x => x.ReservaHasta).Select(x => x.IdPedido).Take(100).ToListAsync(stoppingToken);
                }
                foreach (var id in ids)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    try
                    {
                        using var scope = _scopes.CreateScope();
                        await scope.ServiceProvider.GetRequiredService<PortalPedidoService>().VencerAsync(id);
                    }
                    catch (Exception ex) { _logger.LogError(ex, "No se pudo vencer el pedido {PedidoId}.", id); }
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex) { _logger.LogError(ex, "No se pudo revisar el vencimiento de reservas."); }
        } while (await Esperar(timer, stoppingToken));
    }
    private static async Task<bool> Esperar(PeriodicTimer timer, CancellationToken ct)
    {
        try { return await timer.WaitForNextTickAsync(ct); }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { return false; }
    }
}
