using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models;
public class Usuario
{
    public int IdUsuario { get; set; }
    [Required, StringLength(100)] public string NombreCompleto { get; set; } = string.Empty;
    [Required, StringLength(50)] public string NombreUsuario { get; set; } = string.Empty;
    [Required, StringLength(200)] public string PasswordHash { get; set; } = string.Empty;
    [Required, StringLength(200)] public string PasswordSalt { get; set; } = string.Empty;
    public int IdRol { get; set; }
    public Rol? Rol { get; set; }
    public bool Estado { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
