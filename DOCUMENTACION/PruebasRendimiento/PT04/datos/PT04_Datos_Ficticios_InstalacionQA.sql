/*
 PT-04 | Datos ficticios para prueba de consultas al catalogo.
 ATENCION: este archivo INSERTA 60 productos de laboratorio y sus movimientos
 de stock inicial, exclusivamente en SistemaVentasDB_InstalacionQA.
 NO ejecutarlo en la base original ni en la base de produccion.
 Idempotente: los codigos PT04-0001 a PT04-0060 no se duplican.
 No contiene contrasenas ni datos personales.
*/
IF DB_ID(N'SistemaVentasDB_InstalacionQA') IS NULL
    THROW 54000, 'PT04: No existe SistemaVentasDB_InstalacionQA. Detenido.', 1;
GO
USE [SistemaVentasDB_InstalacionQA];
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
    THROW 54001, 'PT04: BASE INCORRECTA. Detenido para proteger otras bases.', 1;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL OR
       OBJECT_ID(N'dbo.Categorias', N'U') IS NULL OR
       OBJECT_ID(N'dbo.MovimientosInventario', N'U') IS NULL
        THROW 54002, 'PT04: Faltan tablas administrativas. Detenido.', 1;

    DECLARE @IdAdministrador INT;
    SELECT TOP (1) @IdAdministrador = u.IdUsuario
    FROM dbo.Usuarios AS u
    INNER JOIN dbo.Roles AS r ON r.IdRol = u.IdRol
    WHERE r.Nombre = N'Administrador' AND u.Estado = 1
    ORDER BY u.IdUsuario;

    IF @IdAdministrador IS NULL
        THROW 54003, 'PT04: No hay administrador QA activo para los movimientos.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre = N'General')
        INSERT dbo.Categorias (Nombre, Descripcion, Estado)
        VALUES (N'General', N'Categoria para pruebas de catalogo', 1);

    DECLARE @IdCategoria INT;
    SELECT TOP (1) @IdCategoria = IdCategoria
    FROM dbo.Categorias WHERE Nombre = N'General'
    ORDER BY IdCategoria;

    UPDATE dbo.Categorias SET Estado = 1
    WHERE IdCategoria = @IdCategoria AND Estado = 0;

    DECLARE @Nuevos TABLE (IdProducto INT NOT NULL PRIMARY KEY);
    DECLARE @Creados INT;

    ;WITH Numeros AS
    (
        SELECT d.d + 10 * t.d + 1 AS Numero
        FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9)) AS d(d)
        CROSS JOIN (VALUES (0),(1),(2),(3),(4),(5)) AS t(d)
    )
    INSERT dbo.Productos
        (Codigo, Nombre, IdCategoria, PrecioCompra, PrecioVenta,
         Stock, StockMinimo, Estado, FechaCreacion)
    OUTPUT inserted.IdProducto INTO @Nuevos (IdProducto)
    SELECT
        'PT04-' + RIGHT('0000' + CONVERT(VARCHAR(4), n.Numero), 4),
        N'Producto QA PT04 ' + RIGHT('0000' + CONVERT(VARCHAR(4), n.Numero), 4),
        @IdCategoria,
        CONVERT(DECIMAL(18,2), 8.00),
        CONVERT(DECIMAL(18,2), 12.00),
        10, 2, 1, SYSDATETIME()
    FROM Numeros AS n
    WHERE NOT EXISTS
    (
        SELECT 1 FROM dbo.Productos AS p
        WHERE p.Codigo = 'PT04-' + RIGHT('0000' + CONVERT(VARCHAR(4), n.Numero), 4)
    );

    INSERT dbo.MovimientosInventario
        (IdProducto, TipoMovimiento, Cantidad, StockAnterior, StockNuevo,
         Motivo, Fecha, IdUsuario, IdVenta)
    SELECT IdProducto, N'Entrada', 10, 0, 10,
           N'Stock inicial de laboratorio PT04', SYSDATETIME(), @IdAdministrador, NULL
    FROM @Nuevos;

    SELECT @Creados = COUNT(*) FROM @Nuevos;
    COMMIT TRANSACTION;

    SELECT DB_NAME() AS BaseVerificada,
           @Creados AS ProductosNuevosEnEstaEjecucion,
           (SELECT COUNT(*) FROM dbo.Productos WHERE Codigo LIKE 'PT04-%') AS ProductosQAExistentes,
           (SELECT COUNT(*) FROM dbo.MovimientosInventario WHERE Motivo = N'Stock inicial de laboratorio PT04') AS MovimientosQA;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
