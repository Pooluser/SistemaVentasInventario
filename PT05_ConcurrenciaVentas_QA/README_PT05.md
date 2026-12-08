# PT-05 — Concurrencia real de ventas (servicio de negocio + SQL Server)

**ATENCION: ESTA PRUEBA MODIFICA DATOS.** Solo se permite la base `SistemaVentasDB_InstalacionQA`. No es una prueba HTTP/k6: crea ventas reales usando `VentaService.RegistrarAsync` del proyecto, cada llamada con su propio `ApplicationDbContext` y transaccion SQL.

## Qué demuestra

- Se crea un producto de prueba **nuevo y exclusivo PT05-XXXXXXXXXXXX**, inicialmente con **10 unidades**.
- Se lanzan **30 solicitudes de venta de 1 unidad**, con un máximo de **8 simultáneas**.
- Se espera: **10 ventas aceptadas**, **20 rechazos por stock insuficiente**, **0 errores inesperados** y **stock final 0**.
- Se verifica lo persistido en `Productos`, `DetallesVenta`, `MovimientosInventario` y `Ventas`.
- Si se produce un bloqueo, interbloqueo, timeout, inconsistencia o cualquier error inesperado, el programa **no lo oculta**: marca `NO APROBADO`.

**Limitación:** no mide HTTP, autenticacion desde navegador, pagos ni múltiples productos. Es una prueba de la lógica real de servicio y de la base de datos.

## Instalación

1. Extraer y copiar la carpeta `PT05_ConcurrenciaVentas_QA` **al nivel de `SistemaVentasInventario.Web`** dentro del repositorio local.
2. Abrir PowerShell (no es necesario dejar abierto el navegador ni ejecutar el servidor web).
3. Ejecutar:

```powershell
cd "$env:USERPROFILE\Downloads\Repositorio_GitHub_Limpio\SistemaVentasInventario"
$env:ConnectionStrings__DefaultConnection = "Server=POOL;Database=SistemaVentasDB_InstalacionQA;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=False"
dotnet run --project ".\PT05_ConcurrenciaVentas_QA\PT05_ConcurrenciaVentas_QA.csproj"
```

El programa comprueba dos veces el nombre de la base QA antes de hacer cualquier modificacion. **No configurar** `SistemaVentasDB`, `SistemaVentasDB_Pruebas` ni otra base. Las pruebas PT-04 debieron crear la categoría activa `General` y debe existir un administrador QA activo. El programa no utiliza ni imprime contraseñas.

## Evidencia

Guardar una captura de la sección `RESULTADOS PT-05` de PowerShell. El identificador `PT05-...` de cada ejecución permite revisar los datos en SSMS usando `PT05_Verificacion_SSMS.sql`, sin cambiar otras tablas. No escribir "APROBADO" en el informe hasta ver un resultado real.

Las ventas y movimientos quedan en la base QA para auditoría. **Cada repetición crea otro producto PT05 nuevo.** No eliminar ventas manualmente si se desea conservar la evidencia.

## Fuente y objetivo

Se aplica la implementación existente de `VentaService.RegistrarAsync`: transacción `Serializable`, consulta de producto con `UPDLOCK, HOLDLOCK`, validación de stock, descuento de existencias, registro de detalle, movimiento y auditoría, todo dentro de la misma transacción. Es una prueba de integridad bajo concurrencia, no un benchmark de producción.
