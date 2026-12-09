-- PT-07. CONSULTA SOLO LECTURA, para usar DESPUES de ejecutar el programa.
-- Consulta de evidencia correspondiente a la ejecucion observada: producto PT07-7EA37C06CAE0.
-- Se prohibe ejecutar en cualquier base diferente a la QA.
USE SistemaVentasDB_InstalacionQA;
GO
IF DB_NAME() <> 'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51007, 'PT07: solo se permite la base de instalacion QA.', 1;
END;
GO
DECLARE @Codigo NVARCHAR(30) = N'PT07-7EA37C06CAE0';

-- Producto y stock final esperado: 7.
SELECT IdProducto, Codigo, Nombre, Stock, Estado
FROM dbo.Productos WHERE Codigo = @Codigo;

-- Venta esperada: Anulada, Total 36.00.
SELECT v.IdVenta, v.NumeroVenta, v.Estado, v.Total, v.Observacion
FROM dbo.Ventas AS v
JOIN dbo.DetallesVenta AS d ON d.IdVenta = v.IdVenta
JOIN dbo.Productos AS p ON p.IdProducto = d.IdProducto
WHERE p.Codigo = @Codigo;

-- Tres movimientos: alta 0->7, venta 7->4, anulacion 4->7.
SELECT m.IdMovimiento, m.IdVenta, m.TipoMovimiento, m.Cantidad,
       m.StockAnterior, m.StockNuevo, m.Motivo, m.Fecha
FROM dbo.MovimientosInventario AS m
JOIN dbo.Productos AS p ON p.IdProducto = m.IdProducto
WHERE p.Codigo = @Codigo ORDER BY m.IdMovimiento;

-- Auditorias correspondientes a la venta ficticia.
SELECT a.IdAuditoria, a.Modulo, a.Accion, a.Detalle, a.Fecha
FROM dbo.Auditorias AS a
WHERE a.Modulo = N'Ventas'
  AND a.Detalle IN (
    SELECT v.NumeroVenta FROM dbo.Ventas AS v
    JOIN dbo.DetallesVenta AS d ON d.IdVenta = v.IdVenta
    JOIN dbo.Productos AS p ON p.IdProducto = d.IdProducto
    WHERE p.Codigo = @Codigo
  ) ORDER BY a.IdAuditoria;
