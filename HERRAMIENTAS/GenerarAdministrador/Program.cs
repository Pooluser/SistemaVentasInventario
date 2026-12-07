using System.Security.Cryptography;
using System.Text;

static string LeerClave()
{
    var buffer = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return buffer.ToString(); }
        if (key.Key == ConsoleKey.Backspace)
        {
            if (buffer.Length > 0) buffer.Length--;
            continue;
        }
        if (!char.IsControl(key.KeyChar)) buffer.Append(key.KeyChar);
    }
}

Console.WriteLine("Generador local de administrador. No almacena ni muestra la contraseña.");
Console.Write("Contraseña nueva (mínimo 12 caracteres): ");
var clave = LeerClave();
Console.Write("Repetir contraseña: ");
var confirmacion = LeerClave();
if (clave.Length < 12 || clave != confirmacion)
{
    Console.Error.WriteLine("La contraseña debe tener al menos 12 caracteres y coincidir.");
    return;
}
var salt = RandomNumberGenerator.GetBytes(32);
var hash = Rfc2898DeriveBytes.Pbkdf2(clave, salt, 100_000, HashAlgorithmName.SHA256, 32);
var hash64 = Convert.ToBase64String(hash);
var salt64 = Convert.ToBase64String(salt);
Console.WriteLine("
Ejecute esta consulta en la BASE DE PRUEBAS, desde SSMS:");
Console.WriteLine($"""
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre=N'Administrador')
        THROW 50001, 'No se ha creado el rol Administrador', 1;
    IF EXISTS (SELECT 1 FROM dbo.Usuarios WHERE NombreUsuario=N'admin')
        THROW 50002, 'El usuario admin ya existe: no se modificará', 1;
    INSERT INTO dbo.Usuarios (NombreCompleto,NombreUsuario,PasswordHash,PasswordSalt,IdRol,Estado,FechaCreacion)
    SELECT N'Administrador de pruebas',N'admin',N'{hash64}',N'{salt64}',IdRol,1,SYSDATETIME()
    FROM dbo.Roles WHERE Nombre=N'Administrador';
    """);
Console.WriteLine("
Cambie esta contraseña periódicamente y no publique la consulta generada.");
