/*
PRUEBA CONTROLADA DE INSTALACIÓN — CALIDAD DE SOFTWARE
Base exclusiva: SistemaVentasDB_InstalacionQA
Script derivado del esquema administrativo del repositorio para pruebas.
NO INSTALA LAS TABLAS DEL PORTAL CLIENTE (pendiente por verificar).
No ejecutar en producción. No crear credenciales predefinidas.
*/

/*
    SISTEMA DE VENTAS E INVENTARIO
    SQL Server 2022
    Base de datos académica de PRUEBAS: SistemaVentasDB_InstalacionQA

    El administrador inicial no se instala con una contraseña fija.
    Generar una credencial propia siguiendo README.md.
*/

IF DB_ID(N'SistemaVentasDB_InstalacionQA') IS NULL
BEGIN
    CREATE DATABASE SistemaVentasDB_InstalacionQA;
END
GO

USE SistemaVentasDB_InstalacionQA;
GO

SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.Roles', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles
    (
        IdRol INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,
        Nombre NVARCHAR(30) NOT NULL CONSTRAINT UQ_Roles_Nombre UNIQUE
    );
END
GO

IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuarios
    (
        IdUsuario INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuarios PRIMARY KEY,
        NombreCompleto NVARCHAR(100) NOT NULL,
        NombreUsuario NVARCHAR(50) NOT NULL,
        PasswordHash NVARCHAR(200) NOT NULL,
        PasswordSalt NVARCHAR(200) NOT NULL,
        IdRol INT NOT NULL,
        Estado BIT NOT NULL CONSTRAINT DF_Usuarios_Estado DEFAULT(1),
        FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Usuarios_Fecha DEFAULT(SYSDATETIME()),
        CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE(NombreUsuario),
        CONSTRAINT FK_Usuarios_Roles FOREIGN KEY(IdRol) REFERENCES dbo.Roles(IdRol)
    );
END
GO

IF OBJECT_ID(N'dbo.Categorias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categorias
    (
        IdCategoria INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categorias PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL,
        Descripcion NVARCHAR(250) NULL,
        Estado BIT NOT NULL CONSTRAINT DF_Categorias_Estado DEFAULT(1),
        CONSTRAINT UQ_Categorias_Nombre UNIQUE(Nombre)
    );
END
GO

IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos
    (
        IdProducto INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Productos PRIMARY KEY,
        Codigo NVARCHAR(30) NOT NULL,
        Nombre NVARCHAR(120) NOT NULL,
        IdCategoria INT NOT NULL,
        PrecioCompra DECIMAL(18,2) NOT NULL,
        PrecioVenta DECIMAL(18,2) NOT NULL,
        Stock INT NOT NULL CONSTRAINT DF_Productos_Stock DEFAULT(0),
        StockMinimo INT NOT NULL CONSTRAINT DF_Productos_StockMinimo DEFAULT(5),
        Estado BIT NOT NULL CONSTRAINT DF_Productos_Estado DEFAULT(1),
        FechaCreacion DATETIME2(0) NOT NULL CONSTRAINT DF_Productos_Fecha DEFAULT(SYSDATETIME()),
        CONSTRAINT UQ_Productos_Codigo UNIQUE(Codigo),
        CONSTRAINT CK_Productos_PrecioCompra CHECK(PrecioCompra >= 0),
        CONSTRAINT CK_Productos_PrecioVenta CHECK(PrecioVenta > 0),
        CONSTRAINT CK_Productos_Stock CHECK(Stock >= 0),
        CONSTRAINT CK_Productos_StockMinimo CHECK(StockMinimo >= 0),
        CONSTRAINT FK_Productos_Categorias FOREIGN KEY(IdCategoria) REFERENCES dbo.Categorias(IdCategoria)
    );
END
GO

IF OBJECT_ID(N'dbo.Clientes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clientes
    (
        IdCliente INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Clientes PRIMARY KEY,
        Nombre NVARCHAR(120) NOT NULL,
        Documento NVARCHAR(20) NULL,
        Telefono NVARCHAR(20) NULL,
        Email NVARCHAR(120) NULL,
        Direccion NVARCHAR(200) NULL,
        Estado BIT NOT NULL CONSTRAINT DF_Clientes_Estado DEFAULT(1)
    );
END
GO

IF OBJECT_ID(N'dbo.Ventas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ventas
    (
        IdVenta INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Ventas PRIMARY KEY,
        NumeroVenta NVARCHAR(25) NOT NULL,
        Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_Ventas_Fecha DEFAULT(SYSDATETIME()),
        IdCliente INT NULL,
        IdUsuario INT NOT NULL,
        Total DECIMAL(18,2) NOT NULL,
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Ventas_Estado DEFAULT(N'Registrada'),
        Observacion NVARCHAR(300) NULL,
        CONSTRAINT UQ_Ventas_NumeroVenta UNIQUE(NumeroVenta),
        CONSTRAINT CK_Ventas_Total CHECK(Total >= 0),
        CONSTRAINT CK_Ventas_Estado CHECK(Estado IN (N'Registrada', N'Anulada')),
        CONSTRAINT FK_Ventas_Clientes FOREIGN KEY(IdCliente) REFERENCES dbo.Clientes(IdCliente) ON DELETE SET NULL,
        CONSTRAINT FK_Ventas_Usuarios FOREIGN KEY(IdUsuario) REFERENCES dbo.Usuarios(IdUsuario)
    );
END
GO

IF OBJECT_ID(N'dbo.DetallesVenta', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DetallesVenta
    (
        IdDetalleVenta INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DetallesVenta PRIMARY KEY,
        IdVenta INT NOT NULL,
        IdProducto INT NOT NULL,
        Cantidad INT NOT NULL,
        PrecioUnitario DECIMAL(18,2) NOT NULL,
        Subtotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT CK_DetallesVenta_Cantidad CHECK(Cantidad > 0),
        CONSTRAINT CK_DetallesVenta_Precio CHECK(PrecioUnitario >= 0),
        CONSTRAINT CK_DetallesVenta_Subtotal CHECK(Subtotal >= 0),
        CONSTRAINT FK_DetallesVenta_Ventas FOREIGN KEY(IdVenta) REFERENCES dbo.Ventas(IdVenta) ON DELETE CASCADE,
        CONSTRAINT FK_DetallesVenta_Productos FOREIGN KEY(IdProducto) REFERENCES dbo.Productos(IdProducto)
    );
END
GO

IF OBJECT_ID(N'dbo.MovimientosInventario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovimientosInventario
    (
        IdMovimiento INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_MovimientosInventario PRIMARY KEY,
        IdProducto INT NOT NULL,
        TipoMovimiento NVARCHAR(20) NOT NULL,
        Cantidad INT NOT NULL,
        StockAnterior INT NOT NULL,
        StockNuevo INT NOT NULL,
        Motivo NVARCHAR(250) NOT NULL,
        Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_Movimientos_Fecha DEFAULT(SYSDATETIME()),
        IdUsuario INT NOT NULL,
        IdVenta INT NULL,
        CONSTRAINT CK_Movimientos_Tipo CHECK(TipoMovimiento IN (N'Entrada', N'Salida', N'Ajuste')),
        CONSTRAINT CK_Movimientos_Cantidad CHECK(Cantidad > 0),
        CONSTRAINT CK_Movimientos_StockAnterior CHECK(StockAnterior >= 0),
        CONSTRAINT CK_Movimientos_StockNuevo CHECK(StockNuevo >= 0),
        CONSTRAINT FK_Movimientos_Productos FOREIGN KEY(IdProducto) REFERENCES dbo.Productos(IdProducto),
        CONSTRAINT FK_Movimientos_Usuarios FOREIGN KEY(IdUsuario) REFERENCES dbo.Usuarios(IdUsuario),
        CONSTRAINT FK_Movimientos_Ventas FOREIGN KEY(IdVenta) REFERENCES dbo.Ventas(IdVenta)
    );
END
GO

IF OBJECT_ID(N'dbo.Auditorias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Auditorias
    (
        IdAuditoria BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Auditorias PRIMARY KEY,
        IdUsuario INT NULL,
        Modulo NVARCHAR(60) NOT NULL,
        Accion NVARCHAR(30) NOT NULL,
        Detalle NVARCHAR(500) NULL,
        Ip NVARCHAR(60) NULL,
        Fecha DATETIME2(0) NOT NULL CONSTRAINT DF_Auditorias_Fecha DEFAULT(SYSDATETIME()),
        CONSTRAINT FK_Auditorias_Usuarios FOREIGN KEY(IdUsuario) REFERENCES dbo.Usuarios(IdUsuario) ON DELETE SET NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Productos_Nombre' AND object_id=OBJECT_ID(N'dbo.Productos'))
    CREATE INDEX IX_Productos_Nombre ON dbo.Productos(Nombre);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Ventas_Fecha' AND object_id=OBJECT_ID(N'dbo.Ventas'))
    CREATE INDEX IX_Ventas_Fecha ON dbo.Ventas(Fecha DESC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Movimientos_Fecha' AND object_id=OBJECT_ID(N'dbo.MovimientosInventario'))
    CREATE INDEX IX_Movimientos_Fecha ON dbo.MovimientosInventario(Fecha DESC);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name=N'IX_Movimientos_Producto' AND object_id=OBJECT_ID(N'dbo.MovimientosInventario'))
    CREATE INDEX IX_Movimientos_Producto ON dbo.MovimientosInventario(IdProducto, Fecha DESC);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre=N'Administrador')
    INSERT INTO dbo.Roles(Nombre) VALUES(N'Administrador');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE Nombre=N'Vendedor')
    INSERT INTO dbo.Roles(Nombre) VALUES(N'Vendedor');
GO

-- Por seguridad, no se crea un administrador con contraseña fija.
-- Consulte README.md para generar un administrador con contraseña propia.
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre=N'General')
    INSERT INTO dbo.Categorias(Nombre, Descripcion, Estado) VALUES(N'General', N'Categoría por defecto', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre=N'Bebidas')
    INSERT INTO dbo.Categorias(Nombre, Descripcion, Estado) VALUES(N'Bebidas', N'Categoría de demostración', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Categorias WHERE Nombre=N'Limpieza')
    INSERT INTO dbo.Categorias(Nombre, Descripcion, Estado) VALUES(N'Limpieza', N'Categoría de demostración', 1);
GO

PRINT N'Base de datos SistemaVentasDB_InstalacionQA preparada correctamente.';
PRINT N'Configure el primer usuario administrador siguiendo README.md.';
GO
