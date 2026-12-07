using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVentasInventario.Web.Models;
public class DetalleVenta
{
    public int IdDetalleVenta { get; set; }
    public int IdVenta { get; set; }
    public Venta? Venta { get; set; }
    public int IdProducto { get; set; }
    public Producto? Producto { get; set; }
    public int Cantidad { get; set; }
    [Column(TypeName="decimal(18,2)")] public decimal PrecioUnitario { get; set; }
    [Column(TypeName="decimal(18,2)")] public decimal Subtotal { get; set; }
}
