using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace SistemaVentasInventario.Web.Models;
public class Venta
{
    public int IdVenta { get; set; }
    [Required, StringLength(25)] public string NumeroVenta { get; set; } = string.Empty;
    public DateTime Fecha { get; set; } = DateTime.Now;
    public int? IdCliente { get; set; }
    public Cliente? Cliente { get; set; }
    public int IdUsuario { get; set; }
    public Usuario? Usuario { get; set; }
    [Column(TypeName="decimal(18,2)")] public decimal Total { get; set; }
    [Required, StringLength(20)] public string Estado { get; set; } = "Registrada";
    [StringLength(300)] public string? Observacion { get; set; }
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
}
