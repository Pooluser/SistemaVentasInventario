using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models.ViewModels;
public class LoginViewModel
{
    [Required(ErrorMessage="Ingrese el usuario."), StringLength(50), Display(Name="Usuario")]
    public string NombreUsuario { get; set; } = string.Empty;
    [Required(ErrorMessage="Ingrese la contraseña."), DataType(DataType.Password), Display(Name="Contraseña")]
    public string Password { get; set; } = string.Empty;
    [Display(Name="Recordarme")] public bool Recordarme { get; set; }
}
