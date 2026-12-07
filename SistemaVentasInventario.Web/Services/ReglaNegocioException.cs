namespace SistemaVentasInventario.Web.Services;

public sealed class ReglaNegocioException : InvalidOperationException
{
    public ReglaNegocioException(string message) : base(message) { }
}
