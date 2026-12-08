/* PT-05 — Verificación adicional de solo lectura (evidencia del producto ensayado)
   Base exclusiva de QA. No modifica ventas, stock ni cuentas.
*/
IF DB_ID(N'SistemaVentasDB_InstalacionQA') IS NULL
    THROW 55000, 'No existe la base QA.', 1;
GO
USE [SistemaVentasDB_InstalacionQA];
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
    THROW 55001, 'Base de datos incorrecta.', 1;

DECLARE @Codigo NVARCHAR(30) = N'PT05-CFF8717D3251';

-- Resumen de stock, detalles de venta y movimientos.
SELECT p.IdProducto, p.Codigo, p.Nombre, p.Stock AS StockFinal,
       (SELECT COUNT(*) FROM dbo.DetallesVenta d WHERE d.IdProducto=p.IdProducto) AS DetallesVenta,
       (SELECT COALESCE(SUM(d.Cantidad),0) FROM dbo.DetallesVenta d WHERE d.IdProducto=p.IdProducto) AS UnidadesVendidas,
       (SELECT COUNT(*) FROM dbo.MovimientosInventario m WHERE m.IdProducto=p.IdProducto AND m.TipoMovimiento=N'Salida') AS MovimientosSalida,
       (SELECT COALESCE(SUM(m.Cantidad),0) FROM dbo.MovimientosInventario m WHERE m.IdProducto=p.IdProducto AND m.TipoMovimiento=N'Salida') AS UnidadesDescontadas
FROM dbo.Productos p
WHERE p.Codigo=@Codigo;

-- Ventas aceptadas vinculadas al producto.
SELECT v.NumeroVenta, v.Estado, d.Cantidad, d.PrecioUnitario, d.Subtotal
FROM dbo.Productos p
JOIN dbo.DetallesVenta d ON d.IdProducto=p.IdProducto
JOIN dbo.Ventas v ON v.IdVenta=d.IdVenta
WHERE p.Codigo=@Codigo
ORDER BY d.IdVenta;

-- Trazabilidad del stock (entrada inicial y salidas).
SELECT m.IdMovimiento, m.TipoMovimiento, m.Cantidad,
       m.StockAnterior, m.StockNuevo, m.Motivo
FROM dbo.Productos p
JOIN dbo.MovimientosInventario m ON m.IdProducto=p.IdProducto
WHERE p.Codigo=@Codigo
ORDER BY m.IdMovimiento;
