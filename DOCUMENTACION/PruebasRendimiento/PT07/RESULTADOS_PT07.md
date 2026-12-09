# PT-07 — Anulación de ventas, autorización y recuperación de inventario

**Proyecto:** Sistema de Ventas e Inventario — bodega Mi Tienda (Callao)  
**Entorno:** ejecución local de QA, base `SistemaVentasDB_InstalacionQA`  
**Tipo:** prueba de integración del servicio real de ventas con SQL Server y validación posterior por consulta SQL de solo lectura.  
**Alcance:** una ejecución con un producto ficticio, una venta y anulaciones sucesivas; no es una prueba HTTP ni de carga concurrente.

## Objetivo

Comprobar que una venta descuente unidades, que un usuario de rol Vendedor no pueda anularla, que un Administrador pueda hacerlo con restitución correcta del stock y que un segundo intento de anulación no reponga existencias por duplicado.

## Resultados observados

| Elemento | Dato observado |
|---|---|
| Base de datos | `SistemaVentasDB_InstalacionQA` |
| Código del producto | `PT07-7EA37C06CAE0` |
| IdProducto | 62 |
| IdVenta | 11 |
| Número de venta | `V-2026-000011` |
| Stock inicial | 7 |
| Unidades vendidas | 3 |
| Stock tras venta | 4 |
| Anulación por Vendedor | Denegada; stock 4 |
| Anulación por Administrador | Aceptada; stock 7 |
| Segunda anulación | Rechazada; stock permaneció 7 |
| Estado de venta confirmado en SQL | Anulada |
| Total de venta | S/ 36,00 |
| Movimientos | 3 (alta 0→7; salida 7→4; reposición 4→7) |
| Auditorías del módulo Ventas | 2 (Registrar y Anular) |
| Casos aprobados | **7 de 7** |
| Resultado del programa | **APROBADO** |

Las verificaciones del programa fueron satisfactorias y la consulta posterior en SSMS confirmó producto, venta, movimientos y auditorías. El resultado se limita al escenario ejecutado y no demuestra exhaustivamente todas las situaciones posibles de seguridad o integridad.

## Evidencias

- `capturas/01_PT07_7_Casos_Aprobados.png`: salida del programa de prueba, con siete casos aprobados. Se recortó únicamente la línea inferior del prompt de Windows que exponía una ruta local; no se modificaron las métricas.
- `capturas/02_PT07_Verificacion_Datos_SSMS.png`: cuatro conjuntos de resultados SQL correspondientes al producto, la venta, los movimientos y las auditorías.
- `metricas_PT07.csv`: desglose de siete verificaciones.
- `consultas/PT07_Verificacion_Ejecucion_Observada.sql`: consulta de solo lectura con el código concreto de esta ejecución, protegida para ejecutarse solamente sobre la base QA.

## Reproducibilidad y precauciones

El código fuente ejecutable de la prueba está en la carpeta de raíz `PT07_AnulacionVentas_QA` del repositorio. Ejecutarlo de nuevo crea **otro producto** y **otra venta ficticia**, por lo que puede generar un identificador distinto. La consulta adjunta documenta *esta* ejecución; para otras ejecuciones debe utilizarse su nuevo código de producto.

No incorporar credenciales, contraseñas, datos de clientes reales ni bases de producción a estas pruebas. 
