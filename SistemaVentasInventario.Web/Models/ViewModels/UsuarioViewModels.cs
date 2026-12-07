using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models.ViewModels;
public class UsuarioCreateViewModel
{
    [Required, StringLength(100), Display(Name="Nombre completo")] public string NombreCompleto { get; set; } = string.Empty;
    [Required, StringLength(50), Display(Name="Usuario")] public string NombreUsuario { get; set; } = string.Empty;
    [Required, MinLength(8), DataType(DataType.Password), Display(Name="Contraseña")] public string Password { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage="Seleccione un rol."), Display(Name="Rol")] public int IdRol { get; set; }
}
public class UsuarioEditViewModel
{
    public int IdUsuario { get; set; }
    [Required, StringLength(100), Display(Name="Nombre completo")] public string NombreCompleto { get; set; } = string.Empty;
    [Range(1, int.MaxValue, ErrorMessage="Seleccione un rol."), Display(Name="Rol")] public int IdRol { get; set; }
    public bool Estado { get; set; }
}
public class ResetPasswordViewModel
{
    public int IdUsuario { get; set; }
    [Required, MinLength(8), DataType(DataType.Password), Display(Name="Nueva contraseña")] public string Password { get; set; } = string.Empty;
}
