using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
namespace SistemaVentasInventario.Web.Models.Portal;

public class RegistroClienteVM
{
    [Required, StringLength(100), Display(Name = "Nombre completo")] public string Nombre { get; set; } = "";
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(@"[A-Za-z0-9._-]+"), Display(Name = "Usuario")] public string Usuario { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password), Display(Name = "Contraseña")] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password), ErrorMessage = "Las contraseñas no coinciden."), DataType(DataType.Password), Display(Name = "Repetir contraseña")] public string ConfirmarPassword { get; set; } = "";
    [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
    [Required, StringLength(20), Phone, Display(Name = "Teléfono")] public string Telefono { get; set; } = "";
    [StringLength(20)] public string? Documento { get; set; }
}
public class VincularClienteVM
{
    [Range(1, int.MaxValue), Display(Name = "Cliente existente")] public int IdCliente { get; set; }
    [Required, StringLength(50, MinimumLength = 3), RegularExpression(@"[A-Za-z0-9._-]+")] public string Usuario { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password), Display(Name = "Contraseña inicial")] public string Password { get; set; } = "";
    [BindNever, ValidateNever] public List<Cliente> Clientes { get; set; } = new();
}
public class CambiarPasswordVM
{
    [Required, DataType(DataType.Password), Display(Name = "Contraseña actual")] public string Actual { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 10), DataType(DataType.Password), Display(Name = "Nueva contraseña")] public string Nueva { get; set; } = "";
    [Required, Compare(nameof(Nueva)), DataType(DataType.Password), Display(Name = "Repetir nueva contraseña")] public string Confirmar { get; set; } = "";
}
public class CatalogoVM
{
    public string? Buscar { get; set; }
    public int? Categoria { get; set; }
    public int Pagina { get; set; }
    public int Paginas { get; set; }
    public List<Categoria> Categorias { get; set; } = new();
    public List<Producto> Productos { get; set; } = new();
}
public class CarritoVM
{
    public List<CarritoItem> Items { get; set; } = new();
    public decimal Total => Items.Sum(x => x.Producto.PrecioVenta * x.Cantidad);
    public string Huella { get; set; } = "";
    public bool Disponible => Items.Count > 0 && Items.All(x => x.Producto.Estado && x.Producto.Categoria?.Estado == true && x.Cantidad <= x.Producto.Stock);
}
public class CheckoutVM
{
    [Required] public string Metodo { get; set; } = "ContraEntrega";
    public Guid ClaveCheckout { get; set; }
    [Required] public string Huella { get; set; } = "";
    [BindNever, ValidateNever] public CarritoVM Carrito { get; set; } = new();
    [BindNever, ValidateNever] public Cliente Cliente { get; set; } = null!;
    [BindNever, ValidateNever] public List<MetodoDisponible> Metodos { get; set; } = new();
}
public record MetodoDisponible(string Codigo, string Nombre, string Instrucciones);
public class AccionPedidoVM
{
    [Range(1, int.MaxValue)] public int Id { get; set; }
    [Required, StringLength(32)] public string Version { get; set; } = "";
    [StringLength(30)] public string Accion { get; set; } = "";
    [StringLength(120)] public string? Referencia { get; set; }
    [StringLength(300)] public string? Nota { get; set; }
}
public class ListaPedidosVM
{
    public List<PedidoCliente> Pedidos { get; set; } = new();
    public string? Estado { get; set; }
    public bool RevisarPagos { get; set; }
    public int Pagina { get; set; }
    public int Paginas { get; set; }
}
