using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SistemaVentasInventario.Web.Models;

namespace SistemaVentasInventario.Web.Models.ViewModels;

public class ProductoVentaOptionViewModel
{
    public int IdProducto { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal PrecioVenta { get; set; }
    public int Stock { get; set; }
}

public class VentaItemViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un producto válido.")]
    public int IdProducto { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que cero.")]
    public int Cantidad { get; set; } = 1;
}

public class VentaCreateViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente válido o deje el campo vacío.")]
    [Display(Name = "Cliente")]
    public int? IdCliente { get; set; }
    [StringLength(300)]
    public string? Observacion { get; set; }
    [Required, MinLength(1, ErrorMessage = "Agregue al menos un producto a la venta.")]
    public List<VentaItemViewModel> Detalles { get; set; } = new();
    [BindNever, ValidateNever]
    public List<ProductoVentaOptionViewModel> ProductosDisponibles { get; set; } = new();
}

public class ReporteVentasViewModel
{
    [DataType(DataType.Date)] public DateTime Desde { get; set; }
    [DataType(DataType.Date)] public DateTime Hasta { get; set; }
    public List<Venta> Ventas { get; set; } = new();
    public decimal Total { get; set; }
}
