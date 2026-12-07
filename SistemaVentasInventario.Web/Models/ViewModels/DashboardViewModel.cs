namespace SistemaVentasInventario.Web.Models.ViewModels;
public class DashboardViewModel
{
    public int Productos { get; set; }
    public int Clientes { get; set; }
    public int ProductosBajoStock { get; set; }
    public int VentasHoy { get; set; }
    public decimal TotalVentasHoy { get; set; }
    public List<SistemaVentasInventario.Web.Models.Venta> UltimasVentas { get; set; } = new();
}
