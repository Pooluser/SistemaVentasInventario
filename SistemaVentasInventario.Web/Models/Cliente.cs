using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models;
public class Cliente
{
    public int IdCliente { get; set; }
    [Required(ErrorMessage="El nombre o razón social es obligatorio."), StringLength(120), Display(Name="Nombre / Razón social")]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(20)] public string? Documento { get; set; }
    [StringLength(20)] public string? Telefono { get; set; }
    [EmailAddress, StringLength(120)] public string? Email { get; set; }
    [StringLength(200)] public string? Direccion { get; set; }
    public bool Estado { get; set; } = true;
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
