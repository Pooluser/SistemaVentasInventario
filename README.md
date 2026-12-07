# Sistema de Ventas e Inventario — Proyecto de Calidad de Software

Proyecto académico de **ASP.NET Core MVC (.NET 8), C#, Entity Framework Core y SQL Server** utilizado para evaluar calidad de software: casos de prueba, resultados, métricas y criterios de ISO/IEC 25010.

> **Alcance:** este repositorio conserva el código de la aplicación y las pruebas automatizadas. Es una versión de publicación sin credenciales ni archivos personales. El informe académico y las capturas de ejecución constituyen evidencias complementarias; los resultados históricos no se recalculan automáticamente al clonar este repositorio.

## Funcionalidades principales

- Panel administrativo: gestión de usuarios, categorías, productos, clientes, ventas, inventario y reportes.
- Autenticación por cookies y autorización por roles (administrador, vendedor y cliente).
- Contraseñas con PBKDF2-HMAC-SHA256 y salt aleatorio.
- Reglas de negocio: stock suficiente, códigos únicos, cancelación y reversión de movimientos de inventario, auditoría de operaciones.
- Portal de cliente: catálogo, carrito, pedidos, seguimiento, cancelaciones y formas de pago configurables.

## Estructura

```text
SistemaVentasInventario.sln
SistemaVentasInventario.Web/
  Controllers/             Controladores MVC
  Data/                    Entity Framework Core y contexto de datos
  Models/                  Entidades y modelos de vista
  Services/                Reglas de negocio y servicios del portal
  Views/                   Vistas Razor, panel y portal
  wwwroot/                 CSS y JavaScript
  appsettings.json         Plantilla sin claves personales
  appsettings.Portal.json  Configuración pública del portal
SistemaVentasInventario.Tests/    Pruebas xUnit (.NET 10)
BD/                              Script SQL administrativo
DOCUMENTACION/                   Documentación académica original
HERRAMIENTAS/GenerarAdministrador/  Creación local de credenciales iniciales
```

## Requisitos

- Windows y Visual Studio 2022 compatible con el proyecto web .NET 8.
- .NET SDK 8 para el proyecto web; .NET SDK 10 para ejecutar el proyecto de pruebas actual.
- SQL Server (por ejemplo SQL Server 2022) y SQL Server Management Studio.
- Acceso a una instancia SQL Server **de pruebas**, no una base de producción.

## Instalación local (administración)

1. Abra `BD/BD_SistemaVentasInventario_SQLServer2022.txt` en SQL Server Management Studio y revise/ejecute el script en un entorno de pruebas.
2. En `SistemaVentasInventario.Web`, copie `appsettings.Development.example.json` a `appsettings.Development.json`.
3. Modifique solo el archivo `appsettings.Development.json` con el servidor local, manteniendo **SistemaVentasDB_Pruebas** como base de trabajo. No suba este archivo a GitHub: está ignorado por Git.
4. Cree su propio usuario inicial mediante `dotnet run --project HERRAMIENTAS/GenerarAdministrador/GenerarAdministrador.csproj`; introduzca una contraseña nueva. En SSMS, seleccione la base de pruebas y ejecute el SQL generado. El script no contiene contraseñas predeterminadas.
5. Ejecute `dotnet restore SistemaVentasInventario.sln` y `dotnet run --project SistemaVentasInventario.Web/SistemaVentasInventario.Web.csproj` desde PowerShell. Si necesita usar un puerto específico, añada `--urls http://127.0.0.1:5309`.
6. Abra la dirección mostrada por la terminal, inicie sesión con el usuario `admin` y la contraseña definida en el paso anterior.

### Limitación importante del portal de cliente

El archivo SQL incluido corresponde principalmente al esquema administrativo. **Este repositorio no aporta todavía un script independiente completo que cree todas las tablas del portal del cliente**. La configuración y el código de ese módulo están incluidos, pero una instalación desde cero de todas sus funciones necesita completar y verificar ese esquema. No se debe afirmar que el despliegue del portal es totalmente reproducible hasta incorporar el script correspondiente.

## Pruebas y calidad

Para ejecutar las pruebas automatizadas del repositorio (requiere SDK .NET 10):

```powershell
dotnet test .\SistemaVentasInventario.Tests\SistemaVentasInventario.Tests.csproj
```

Para generar cobertura con Coverlet:

```powershell
dotnet test .\SistemaVentasInventario.Tests\SistemaVentasInventario.Tests.csproj --collect:"XPlat Code Coverage"
```

Las mediciones de rendimiento y de cobertura consignadas en el informe académico son resultados puntuales del entorno evaluado y deben interpretarse con esas condiciones.

## Uso según rol

- **Administrador:** catálogo, usuarios, clientes, registro y anulación de ventas, entradas de inventario, kardex e informes.
- **Vendedor:** funciones operativas autorizadas, según las restricciones implementadas.
- **Cliente:** catálogo, carrito, creación y seguimiento de pedidos, cancelaciones cuando corresponda.

## Seguridad y publicación

- No se incluyen contraseñas iniciales fijas ni bases de datos con información real.
- La conexión incluida es un ejemplo apuntando a `localhost` y a `SistemaVentasDB_Pruebas`.
- No publique su archivo `appsettings.Development.json`, respaldos `.bak`, archivos `.mdf` ni llaves privadas.
- Para uso real fuera de un laboratorio, revise certificados HTTPS, secretos, protección de datos, controles de acceso y políticas de contraseñas.

## Documentación

Consulte `DOCUMENTACION/` y el informe académico de Calidad de Software para las pruebas funcionales, métricas, matriz de riesgos y propuestas de mejora.
