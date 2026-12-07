using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models;
public class Rol
{
    public int IdRol { get; set; }
    [Required, StringLength(30)] public string Nombre { get; set; } = string.Empty;
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
