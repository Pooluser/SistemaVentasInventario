using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models;
public class MovimientoInventario
{
    public int IdMovimiento { get; set; }
    public int IdProducto { get; set; }
    public Producto? Producto { get; set; }
    [Required, StringLength(20)] public string TipoMovimiento { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public int StockAnterior { get; set; }
    public int StockNuevo { get; set; }
    [Required, StringLength(250)] public string Motivo { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.Now;
    public int IdUsuario { get; set; }
    public Usuario? Usuario { get; set; }
    public int? IdVenta { get; set; }
    public Venta? Venta { get; set; }
}
