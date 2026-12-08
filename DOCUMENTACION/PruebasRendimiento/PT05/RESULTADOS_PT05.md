# PT-05 — Prueba de concurrencia e integridad del inventario

## Objetivo
Comprobar la consistencia del inventario cuando varias solicitudes de venta intentan consumir un mismo producto con existencias limitadas.

## Entorno y alcance
- Aplicación: SistemaVentasInventario (.NET 8 / Entity Framework Core / SQL Server).
- Base aislada: `SistemaVentasDB_InstalacionQA`.
- Ejecución: aplicación de consola que invoca `VentaService.RegistrarAsync` mediante contextos independientes de Entity Framework Core.
- Producto ficticio generado: `PT05-CFF8717D3251` (IdProducto: 61).
- Stock inicial: 10 unidades.
- 30 intentos de venta de 1 unidad, con hasta 8 operaciones concurrentes.
- Fecha de ejecución: 2026-12-07 (registro de SQL Server en hora local de la prueba).

## Resultados observados

| Métrica | Resultado | Criterio esperado |
| --- | ---: | ---: |
| Intentos de venta | 30 | 30 |
| Ventas aceptadas | 10 | 10 |
| Rechazos por stock insuficiente | 20 | 20 |
| Errores inesperados | 0 | 0 |
| Stock final | 0 | 0 |
| Detalles de venta almacenados | 10 | 10 |
| Movimientos de salida almacenados | 10 | 10 |
| Unidades vendidas según detalles | 10 | 10 |
| Unidades descontadas según movimientos | 10 | 10 |
| Secuencia de stock coherente | Sí | Sí |
| Tiempo total medido por la consola | 0,20 s | Indicador descriptivo |
| Resultado de integridad | APROBADO | APROBADO |

La aplicación informó `RESULTADO DE INTEGRIDAD: APROBADO`. Una consulta posterior y separada en SSMS confirmó que el producto con `IdProducto = 61` quedó con `Stock = 0` en la base QA.

## Evidencias
- `capturas/01_PT05_Resultados_Concurrencia.webp`: salida final de la prueba de servicio, con ventas, rechazos, inventario y coherencia de movimientos.
- `capturas/02_PT05_Stock_Final_SSMS.png`: consulta posterior en SQL Server que confirma el stock persistido.
- `scripts/PT05_Verificacion_Evidencia_Actual.sql`: consultas complementarias de solo lectura sobre el mismo producto.
- `metricas_PT05.csv`: resultados tabulares del escenario.

## Interpretación y límites
**Resultado satisfactorio en el escenario específico ensayado.** Los 10 registros aceptados consumieron exactamente las 10 unidades disponibles; el servicio rechazó otros 20 intentos sin dejar stock negativo. Las salidas, cantidades y detalles guardados coincidieron, según la validación del ejecutable.

Esta prueba no equivale a 30 usuarios reales navegando al mismo tiempo, ni mide HTTP, pagos, autenticación web, procesos de pedidos del portal o capacidad de producción. El dato de 0,20 s mide la ejecución del escenario local específico; no es una medida de latencia de transacciones individuales ni una garantía general de rendimiento.

## Precauciones
**No ejecutar en bases de producción ni compartir credenciales.** El proyecto de prueba está preparado para aceptar solo el nombre de la base `SistemaVentasDB_InstalacionQA`. Repetirlo crea otro producto ficticio, ventas y movimientos adicionales. No borrar directamente registros de ventas si se desea mantener la trazabilidad de la evidencia.
