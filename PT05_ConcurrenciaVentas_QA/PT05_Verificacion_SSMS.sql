/*
 PT-05 | CONSULTA DE VERIFICACION - SOLO LECTURA
 Reemplazar el valor de @Codigo por el Codigo del producto que imprime PT-05.
 No contiene credenciales. No realiza INSERT, UPDATE ni DELETE.
*/
IF DB_ID(N'SistemaVentasDB_InstalacionQA') IS NULL
    THROW 55000, 'PT05: No existe la base QA.', 1;
GO
USE [SistemaVentasDB_InstalacionQA];
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
    THROW 55001, 'PT05: BASE INCORRECTA.', 1;
GO
DECLARE @Codigo NVARCHAR(30) = N'PT05-REEMPLAZAR';
IF @Codigo = N'PT05-REEMPLAZAR' OR @Codigo NOT LIKE N'PT05-%'
    THROW 55002, 'PT05: Reemplaza @Codigo con el codigo real mostrado en PowerShell.', 1;

SELECT p.Codigo, p.Nombre, p.Stock AS StockFinal, p.PrecioVenta,
       (SELECT COUNT(*) FROM dbo.DetallesVenta AS d WHERE d.IdProducto = p.IdProducto) AS DetallesVenta,
       (SELECT COALESCE(SUM(d.Cantidad),0) FROM dbo.DetallesVenta AS d WHERE d.IdProducto = p.IdProducto) AS UnidadesVendidas,
       (SELECT COUNT(*) FROM dbo.MovimientosInventario AS m WHERE m.IdProducto = p.IdProducto AND m.TipoMovimiento = N'Salida') AS MovimientosSalida,
       (SELECT COALESCE(SUM(m.Cantidad),0) FROM dbo.MovimientosInventario AS m WHERE m.IdProducto = p.IdProducto AND m.TipoMovimiento = N'Salida') AS UnidadesDescontadas
FROM dbo.Productos AS p
WHERE p.Codigo = @Codigo;

SELECT v.NumeroVenta, v.Estado, d.Cantidad, d.PrecioUnitario, d.Subtotal
FROM dbo.Productos AS p
JOIN dbo.DetallesVenta AS d ON d.IdProducto = p.IdProducto
JOIN dbo.Ventas AS v ON v.IdVenta = d.IdVenta
WHERE p.Codigo = @Codigo
ORDER BY d.IdVenta;

SELECT m.IdMovimiento, m.TipoMovimiento, m.Cantidad,
       m.StockAnterior, m.StockNuevo, m.Motivo
FROM dbo.Productos AS p
JOIN dbo.MovimientosInventario AS m ON m.IdProducto = p.IdProducto
WHERE p.Codigo = @Codigo
ORDER BY m.IdMovimiento;
