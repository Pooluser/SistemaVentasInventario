using System.Security.Cryptography;
using System.Text;

static string LeerClave()
{
    var buffer = new StringBuilder();
    while (true)
    {
        var tecla = Console.ReadKey(intercept: true);
        if (tecla.Key == ConsoleKey.Enter)
        {
            Console.WriteLine();
            return buffer.ToString();
        }
        if (tecla.Key == ConsoleKey.Backspace)
        {
            if (buffer.Length > 0) buffer.Length--;
            continue;
        }
        if (!char.IsControl(tecla.KeyChar)) buffer.Append(tecla.KeyChar);
    }
}

Console.WriteLine("PT-02: Creación de un administrador para la base aislada de instalación.");
Console.Write("Contraseña nueva (mínimo 12 caracteres): ");
var clave = LeerClave();
Console.Write("Repita la contraseña: ");
var confirmacion = LeerClave();
if (clave.Length < 12 || clave != confirmacion)
{
    Console.Error.WriteLine("Las contraseñas deben coincidir y tener al menos 12 caracteres.");
    return;
}

var salt = RandomNumberGenerator.GetBytes(32);
var hash = Rfc2898DeriveBytes.Pbkdf2(clave, salt, 100_000, HashAlgorithmName.SHA256, 32);
var hash64 = Convert.ToBase64String(hash);
var salt64 = Convert.ToBase64String(salt);

Console.WriteLine("\nCopie la consulta a SSMS. Seleccione solo SistemaVentasDB_InstalacionQA.");
Console.WriteLine("No publique, comparta ni capture la consulta generada.");
Console.WriteLine($"""
    USE [SistemaVentasDB_InstalacionQA];
    GO
    SET NOCOUNT ON;
    IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
        THROW 50000, 'Base incorrecta: operación cancelada.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre = N'Administrador')
        THROW 50001, 'No existe el rol Administrador.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario = N'admin')
        THROW 50002, 'El usuario admin ya existe. No se realizaron cambios.', 1;
    INSERT INTO dbo.Usuarios
        (NombreCompleto, NombreUsuario, PasswordHash, PasswordSalt, IdRol, Estado, FechaCreacion)
    SELECT N'Administrador de pruebas', N'admin', N'{hash64}', N'{salt64}', IdRol, 1, SYSDATETIME()
    FROM dbo.Roles
    WHERE Nombre = N'Administrador';
    SELECT DB_NAME() AS BaseActual, NombreUsuario, Estado
    FROM dbo.Usuarios WHERE NombreUsuario = N'admin';
    """);
