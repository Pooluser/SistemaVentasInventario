using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVentasInventario.Web.Models;
public class Producto
{
    public int IdProducto { get; set; }
    [Required(ErrorMessage="El código es obligatorio."), StringLength(30)] public string Codigo { get; set; } = string.Empty;
    [Required(ErrorMessage="El nombre es obligatorio."), StringLength(120)] public string Nombre { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage="Seleccione una categoría.")] public int IdCategoria { get; set; }
    public Categoria? Categoria { get; set; }
    [Range(0, 9999999), Column(TypeName="decimal(18,2)"), Display(Name="Precio de compra")] public decimal PrecioCompra { get; set; }
    [Range(0.01, 9999999), Column(TypeName="decimal(18,2)"), Display(Name="Precio de venta")] public decimal PrecioVenta { get; set; }
    [Range(0, int.MaxValue)] public int Stock { get; set; }
    [Range(0, int.MaxValue), Display(Name="Stock mínimo")] public int StockMinimo { get; set; } = 5;
    public bool Estado { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
}
