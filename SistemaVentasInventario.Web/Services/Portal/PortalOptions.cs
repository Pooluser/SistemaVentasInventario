using System.ComponentModel.DataAnnotations;
using System.Globalization;
using SistemaVentasInventario.Web.Models.Portal;
namespace SistemaVentasInventario.Web.Services.Portal;

public class PortalOptions
{
    [Required, StringLength(80)] public string NombreTienda { get; set; } = "Mi tienda";
    [Required, StringLength(250)] public string Recojo { get; set; } = "Coordina el lugar y horario de recojo con el vendedor.";
    [Range(1, 168)] public int HorasReserva { get; set; } = 24;
    public bool PagoAlRecoger { get; set; } = true;
    public DestinoPago Transferencia { get; set; } = new();
    public DestinoPago Yape { get; set; } = new();
    public DestinoPago Plin { get; set; } = new();
    public List<MetodoDisponible> Metodos()
    {
        var m = new List<MetodoDisponible>();
        if (PagoAlRecoger) m.Add(new("ContraEntrega", "Pago al recoger", "Paga al vendedor cuando recojas tu pedido. " + Recojo));
        Agregar(Transferencia, "Transferencia", "Transferencia bancaria");
        Agregar(Yape, "Yape", "Yape"); Agregar(Plin, "Plin", "Plin");
        return m;
        void Agregar(DestinoPago d, string codigo, string nombre)
        {
            if (!d.Habilitado || string.IsNullOrWhiteSpace(d.Titular) || string.IsNullOrWhiteSpace(d.Destino)) return;
            var texto = $"{nombre}. Titular: {d.Titular.Trim()}. Destino: {d.Destino.Trim()}. Reporta el número de operación después de pagar.";
            if (texto.Length <= 500) m.Add(new(codigo, nombre, texto));
        }
    }
}
public class DestinoPago
{
    public bool Habilitado { get; set; }
    public string Titular { get; set; } = "";
    public string Destino { get; set; } = "";
}
public static class PortalTexto
{
    public static string Dinero(decimal valor) => "S/ " + valor.ToString("N2", CultureInfo.GetCultureInfo("es-PE"));
    // Las fechas del portal se guardan en UTC; Perú usa UTC-5.
    public static string Fecha(DateTime utc) => utc.AddHours(-5).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
    public static string Metodo(string codigo) => codigo switch { "ContraEntrega" => "Pago al recoger", "Transferencia" => "Transferencia bancaria", _ => codigo };
    public static string Pago(string estado) => estado switch { "Reportado" => "En revisión", "ReembolsoPendiente" => "Reembolso pendiente", _ => estado };
    public static bool Cerrado(string estado) => estado is "Cancelado" or "Vencido" or "Entregado";
}
