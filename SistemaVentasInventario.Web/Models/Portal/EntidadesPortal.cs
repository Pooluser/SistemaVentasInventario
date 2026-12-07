using System.ComponentModel.DataAnnotations;
namespace SistemaVentasInventario.Web.Models.Portal;

public class CuentaCliente
{
    public int IdCuentaCliente { get; set; }
    public int IdUsuario { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public int IdCliente { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public DateTime FechaCreacion { get; set; }
}
public class CarritoItem
{
    public int IdUsuario { get; set; }
    public int IdProducto { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }
    public DateTime FechaActualizacion { get; set; }
}
public class PedidoCliente
{
    public int IdPedido { get; set; }
    [MaxLength(25)] public string NumeroPedido { get; set; } = "";
    public int IdUsuario { get; set; }
    public int IdCliente { get; set; }
    [MaxLength(120)] public string NombreCliente { get; set; } = "";
    [MaxLength(20)] public string Telefono { get; set; } = "";
    [MaxLength(120)] public string Email { get; set; } = "";
    [MaxLength(20)] public string Estado { get; set; } = "Pendiente";
    public decimal Total { get; set; }
    public DateTime Fecha { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public DateTime ReservaHasta { get; set; }
    public int? IdVenta { get; set; }
    public Guid ClaveCheckout { get; set; }
    [Timestamp] public byte[] Version { get; set; } = Array.Empty<byte>();
    public PagoPedido Pago { get; set; } = null!;
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    public ICollection<HistorialPedido> Historial { get; set; } = new List<HistorialPedido>();
}
public class DetallePedido
{
    public int IdDetallePedido { get; set; }
    public int IdPedido { get; set; }
    public PedidoCliente Pedido { get; set; } = null!;
    public int IdProducto { get; set; }
    [MaxLength(30)] public string Codigo { get; set; } = "";
    [MaxLength(120)] public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public int IdMovimientoReserva { get; set; }
    public MovimientoInventario MovimientoReserva { get; set; } = null!;
}
public class PagoPedido
{
    public int IdPagoPedido { get; set; }
    public int IdPedido { get; set; }
    public PedidoCliente Pedido { get; set; } = null!;
    [MaxLength(20)] public string Metodo { get; set; } = "";
    [MaxLength(25)] public string Estado { get; set; } = "Pendiente";
    public decimal Importe { get; set; }
    [MaxLength(500)] public string Instrucciones { get; set; } = "";
    [MaxLength(80)] public string? ReferenciaCliente { get; set; }
    [MaxLength(120)] public string? ReferenciaVerificada { get; set; }
    [MaxLength(300)] public string? Observacion { get; set; }
    public DateTime? FechaReporte { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public int? IdUsuarioConfirma { get; set; }
    public DateTime? FechaReembolso { get; set; }
    public int? IdUsuarioReembolsa { get; set; }
    [MaxLength(120)] public string? ReferenciaReembolso { get; set; }
}
public class HistorialPedido
{
    public int IdHistorialPedido { get; set; }
    public int IdPedido { get; set; }
    public PedidoCliente Pedido { get; set; } = null!;
    public DateTime Fecha { get; set; }
    [MaxLength(20)] public string Actor { get; set; } = "";
    [MaxLength(20)] public string EstadoPedido { get; set; } = "";
    [MaxLength(25)] public string EstadoPago { get; set; } = "";
    [MaxLength(300)] public string Descripcion { get; set; } = "";
}
