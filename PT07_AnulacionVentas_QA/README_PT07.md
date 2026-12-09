# PT-07 — Anulación y recuperación de stock (entorno QA)

**Tipo:** prueba de integración del servicio de ventas con SQL Server.

## Objetivo

Comprobar que `VentaService.RegistrarAsync` descuente inventario, que `VentaService.AnularAsync` pueda reponerlo únicamente con un Administrador y que una segunda anulación sea rechazada sin duplicar las unidades. Se comprueba también la consistencia de detalles, movimientos y auditoría.

## Requisitos

- Proyecto `SistemaVentasInventario` con .NET 8 y SQL Server `POOL`.
- Base `SistemaVentasDB_InstalacionQA`, con datos de PT-04 y una categoría `General` activa.
- Usuario activo `vendedor_qa06` con rol `Vendedor` (creado en PT-06) y un `Administrador` activo.
- Aplicación web cerrada en la copia del repositorio, para evitar el bloqueo de `SistemaVentasInventario.Web.exe` durante la compilación.

## Ejecutar

Copia la carpeta `PT07_AnulacionVentas_QA` junto a `SistemaVentasInventario.Web` y `SistemaVentasInventario.Tests` dentro del repositorio. Desde PowerShell:

```powershell
cd "$env:USERPROFILE\Downloads\Repositorio_GitHub_Limpio\SistemaVentasInventario"
$env:ConnectionStrings__DefaultConnection = "Server=POOL;Database=SistemaVentasDB_InstalacionQA;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=False"
dotnet run --project ".\PT07_AnulacionVentas_QA\PT07_AnulacionVentas_QA.csproj"
```

## Resultados esperados (NO son resultados observados)

1. DB QA y roles verificados.
2. Producto nuevo con stock 7 y movimiento de alta.
3. Venta de 3 unidades por Vendedor, stock 4.
4. Solicitud de anulación por Vendedor rechazada, stock 4.
5. Anulación por Administrador aceptada, stock 7 y venta `Anulada`.
6. Segunda anulación por Administrador rechazada, stock 7.
7. Datos, movimientos `0→7→4→7` y auditoría coherentes.

El programa muestra `RESULTADO DE INTEGRIDAD PT-07: APROBADO` **solo si todas las comprobaciones terminan correctamente**. Un error no debe presentarse como aprobación.

## Precauciones

- La prueba INSERTA un producto y una venta ficticia, y registra movimientos y auditorías en la **base QA solamente**. Los datos permanecen para evidencia.
- El programa verifica dos veces el nombre exacto de la base de datos; no utilices bases de producción.
- **Ejecutar una vez y revisar el resultado antes de repetir**: cada ejecución crea un nuevo producto y una nueva venta.
- No se requieren contraseñas ni credenciales escritas dentro del código.
- La prueba llama al servicio directamente, **no prueba el formulario web ni carga concurrente de anulaciones**.
- Para una comprobación externa, abre `PT07_Verificacion_SSMS.sql` y reemplaza el código del producto.
- Antes de subir capturas a GitHub público, oculta rutas privadas si no deseas divulgarlas.
