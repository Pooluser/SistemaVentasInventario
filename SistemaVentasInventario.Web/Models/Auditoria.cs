using System.ComponentModel.DataAnnotations;

namespace SistemaVentasInventario.Web.Models;

public class Auditoria
{
    [Key]
    public long IdAuditoria { get; set; }

    public int? IdUsuario { get; set; }

    public Usuario? Usuario { get; set; }

    [Required, StringLength(60)]
    public string Modulo { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string Accion { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Detalle { get; set; }

    [StringLength(60)]
    public string? Ip { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;
}
