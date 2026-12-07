using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace SistemaVentasInventario.Web.Data;

// Solo traduce conflictos conocidos. Los fallos desconocidos conservan su diagnóstico.
public static class DatabaseErrors
{
    private static SqlException? SqlError(Exception ex)
    {
        for (Exception? current = ex; current is not null; current = current.InnerException)
            if (current is SqlException sql) return sql;
        return null;
    }

    public static bool EsConflicto(Exception ex) =>
        ex is DbUpdateConcurrencyException ||
        SqlError(ex)?.Number is 2601 or 2627 or 547 or 1205 or 1222;

    public static string Mensaje(Exception ex) => SqlError(ex)?.Number switch
    {
        2601 or 2627 => "Ya existe un registro con ese código, nombre, usuario o documento. Revise los datos.",
        547 => "No se pudo guardar: un dato relacionado no existe o incumple una regla de la base de datos.",
        1205 or 1222 => "La operación se canceló por un conflicto con otra operación. Actualice los datos y vuelva a intentar.",
        _ => "El registro cambió o fue eliminado por otro usuario. Actualice los datos antes de guardar."
    };
}
