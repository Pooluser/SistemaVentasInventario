using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models.ViewModels;
public class InventarioEntradaViewModel
{
    [Required, Range(1, int.MaxValue), Display(Name="Producto")] public int IdProducto { get; set; }
    [Range(1, int.MaxValue)] public int Cantidad { get; set; }
    [Required, StringLength(250)] public string Motivo { get; set; } = "Ingreso de mercadería";
}
