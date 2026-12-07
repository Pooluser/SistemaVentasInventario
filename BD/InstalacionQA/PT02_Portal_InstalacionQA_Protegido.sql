/*
 PT-02 | Instalacion de esquema del portal de clientes.
 Destino exclusivo: SistemaVentasDB_InstalacionQA
 Script derivado del esquema exportado desde SistemaVentasDB_Pruebas.
 No contiene datos ni instrucciones de eliminacion. Ejecutar una sola vez.
*/
IF DB_ID(N'SistemaVentasDB_InstalacionQA') IS NULL
BEGIN
    THROW 51000, 'PT02: No existe la base SistemaVentasDB_InstalacionQA.', 1;
END;
GO
USE [SistemaVentasDB_InstalacionQA];
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Table [dbo].[CarritoItems]    Script Date: 6/12/2026 23:45:27 ******/
SET ANSI_NULLS ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET QUOTED_IDENTIFIER ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
CREATE TABLE [dbo].[CarritoItems](
	[IdUsuario] [int] NOT NULL,
	[IdProducto] [int] NOT NULL,
	[Cantidad] [int] NOT NULL,
	[FechaActualizacion] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdUsuario] ASC,
	[IdProducto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Table [dbo].[CuentasCliente]    Script Date: 6/12/2026 23:45:27 ******/
SET ANSI_NULLS ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET QUOTED_IDENTIFIER ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
CREATE TABLE [dbo].[CuentasCliente](
	[IdCuentaCliente] [int] IDENTITY(1,1) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdCliente] [int] NOT NULL,
	[FechaCreacion] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCuentaCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdCliente] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Table [dbo].[DetallesPedido]    Script Date: 6/12/2026 23:45:27 ******/
SET ANSI_NULLS ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET QUOTED_IDENTIFIER ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
CREATE TABLE [dbo].[DetallesPedido](
	[IdDetallePedido] [int] IDENTITY(1,1) NOT NULL,
	[IdPedido] [int] NOT NULL,
	[IdProducto] [int] NOT NULL,
	[Codigo] [nvarchar](30) NOT NULL,
	[Nombre] [nvarchar](120) NOT NULL,
	[Cantidad] [int] NOT NULL,
	[PrecioUnitario] [decimal](18, 2) NOT NULL,
	[Subtotal] [decimal](18, 2) NOT NULL,
	[IdMovimientoReserva] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdDetallePedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdPedido] ASC,
	[IdProducto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Table [dbo].[HistorialPedidos]    Script Date: 6/12/2026 23:45:27 ******/
SET ANSI_NULLS ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET QUOTED_IDENTIFIER ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
CREATE TABLE [dbo].[HistorialPedidos](
	[IdHistorialPedido] [int] IDENTITY(1,1) NOT NULL,
	[IdPedido] [int] NOT NULL,
	[Fecha] [datetime2](0) NOT NULL,
	[Actor] [nvarchar](20) NOT NULL,
	[EstadoPedido] [nvarchar](20) NOT NULL,
	[EstadoPago] [nvarchar](25) NOT NULL,
	[Descripcion] [nvarchar](300) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdHistorialPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Table [dbo].[PagosPedido]    Script Date: 6/12/2026 23:45:27 ******/
SET ANSI_NULLS ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET QUOTED_IDENTIFIER ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
CREATE TABLE [dbo].[PagosPedido](
	[IdPagoPedido] [int] IDENTITY(1,1) NOT NULL,
	[IdPedido] [int] NOT NULL,
	[Metodo] [nvarchar](20) NOT NULL,
	[Estado] [nvarchar](25) NOT NULL,
	[Importe] [decimal](18, 2) NOT NULL,
	[Instrucciones] [nvarchar](500) NOT NULL,
	[ReferenciaCliente] [nvarchar](80) NULL,
	[ReferenciaVerificada] [nvarchar](120) NULL,
	[Observacion] [nvarchar](300) NULL,
	[FechaReporte] [datetime2](0) NULL,
	[FechaConfirmacion] [datetime2](0) NULL,
	[IdUsuarioConfirma] [int] NULL,
	[FechaReembolso] [datetime2](0) NULL,
	[IdUsuarioReembolsa] [int] NULL,
	[ReferenciaReembolso] [nvarchar](120) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPagoPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Table [dbo].[PedidosCliente]    Script Date: 6/12/2026 23:45:27 ******/
SET ANSI_NULLS ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET QUOTED_IDENTIFIER ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
CREATE TABLE [dbo].[PedidosCliente](
	[IdPedido] [int] IDENTITY(1,1) NOT NULL,
	[NumeroPedido] [nvarchar](25) NOT NULL,
	[IdUsuario] [int] NOT NULL,
	[IdCliente] [int] NOT NULL,
	[NombreCliente] [nvarchar](120) NOT NULL,
	[Telefono] [nvarchar](20) NOT NULL,
	[Email] [nvarchar](120) NOT NULL,
	[Estado] [nvarchar](20) NOT NULL,
	[Total] [decimal](18, 2) NOT NULL,
	[Fecha] [datetime2](0) NOT NULL,
	[FechaActualizacion] [datetime2](0) NOT NULL,
	[ReservaHasta] [datetime2](0) NOT NULL,
	[IdVenta] [int] NULL,
	[ClaveCheckout] [uniqueidentifier] NOT NULL,
	[Version] [timestamp] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IdPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[IdUsuario] ASC,
	[ClaveCheckout] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[NumeroPedido] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Index [IX_Portal_Historial]    Script Date: 6/12/2026 23:45:27 ******/
CREATE NONCLUSTERED INDEX [IX_Portal_Historial] ON [dbo].[HistorialPedidos]
(
	[IdPedido] ASC,
	[Fecha] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET ANSI_PADDING ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Index [UX_Portal_ReferenciaPago]    Script Date: 6/12/2026 23:45:27 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Portal_ReferenciaPago] ON [dbo].[PagosPedido]
(
	[Metodo] ASC,
	[ReferenciaVerificada] ASC
)
WHERE ([ReferenciaVerificada] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Index [IX_Portal_ClienteFecha]    Script Date: 6/12/2026 23:45:27 ******/
CREATE NONCLUSTERED INDEX [IX_Portal_ClienteFecha] ON [dbo].[PedidosCliente]
(
	[IdUsuario] ASC,
	[Fecha] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
SET ANSI_PADDING ON
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Index [IX_Portal_Reservas]    Script Date: 6/12/2026 23:45:27 ******/
CREATE NONCLUSTERED INDEX [IX_Portal_Reservas] ON [dbo].[PedidosCliente]
(
	[Estado] ASC,
	[ReservaHasta] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
/****** Object:  Index [UX_Portal_Venta]    Script Date: 6/12/2026 23:45:27 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_Portal_Venta] ON [dbo].[PedidosCliente]
(
	[IdVenta] ASC
)
WHERE ([IdVenta] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[CarritoItems]  WITH CHECK ADD FOREIGN KEY([IdProducto])
REFERENCES [dbo].[Productos] ([IdProducto])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[CarritoItems]  WITH CHECK ADD FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[CuentasCliente]  WITH CHECK ADD FOREIGN KEY([IdCliente])
REFERENCES [dbo].[Clientes] ([IdCliente])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[CuentasCliente]  WITH CHECK ADD FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD FOREIGN KEY([IdMovimientoReserva])
REFERENCES [dbo].[MovimientosInventario] ([IdMovimiento])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD FOREIGN KEY([IdPedido])
REFERENCES [dbo].[PedidosCliente] ([IdPedido])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD FOREIGN KEY([IdProducto])
REFERENCES [dbo].[Productos] ([IdProducto])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[HistorialPedidos]  WITH CHECK ADD FOREIGN KEY([IdPedido])
REFERENCES [dbo].[PedidosCliente] ([IdPedido])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD FOREIGN KEY([IdPedido])
REFERENCES [dbo].[PedidosCliente] ([IdPedido])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD FOREIGN KEY([IdUsuarioConfirma])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD FOREIGN KEY([IdUsuarioReembolsa])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PedidosCliente]  WITH CHECK ADD FOREIGN KEY([IdCliente])
REFERENCES [dbo].[Clientes] ([IdCliente])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PedidosCliente]  WITH CHECK ADD FOREIGN KEY([IdUsuario])
REFERENCES [dbo].[Usuarios] ([IdUsuario])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PedidosCliente]  WITH CHECK ADD FOREIGN KEY([IdVenta])
REFERENCES [dbo].[Ventas] ([IdVenta])
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[CarritoItems]  WITH CHECK ADD CHECK  (([Cantidad]>=(1) AND [Cantidad]<=(999)))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD CHECK  (([Cantidad]>=(1) AND [Cantidad]<=(999)))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD CHECK  (([PrecioUnitario]>(0)))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD CHECK  (([Subtotal]>(0)))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[DetallesPedido]  WITH CHECK ADD CHECK  (([Subtotal]=[PrecioUnitario]*[Cantidad]))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[HistorialPedidos]  WITH CHECK ADD CHECK  (([Actor]=N'Sistema' OR [Actor]=N'Personal' OR [Actor]=N'Cliente'))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD CHECK  (([Estado]=N'Reembolsado' OR [Estado]=N'ReembolsoPendiente' OR [Estado]=N'Rechazado' OR [Estado]=N'Confirmado' OR [Estado]=N'Reportado' OR [Estado]=N'Pendiente'))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD CHECK  (([Importe]>(0)))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD CHECK  (([Metodo]=N'Plin' OR [Metodo]=N'Yape' OR [Metodo]=N'Transferencia' OR [Metodo]=N'ContraEntrega'))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD CHECK  ((NOT ([Estado]=N'Reembolsado' OR [Estado]=N'ReembolsoPendiente' OR [Estado]=N'Confirmado') OR [FechaConfirmacion] IS NOT NULL AND [IdUsuarioConfirma] IS NOT NULL AND [ReferenciaVerificada] IS NOT NULL))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD CHECK  (([Estado]<>N'Reportado' OR [ReferenciaCliente] IS NOT NULL AND [FechaReporte] IS NOT NULL))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PagosPedido]  WITH CHECK ADD CHECK  (([Estado]<>N'Reembolsado' OR [FechaReembolso] IS NOT NULL AND [IdUsuarioReembolsa] IS NOT NULL AND [ReferenciaReembolso] IS NOT NULL))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PedidosCliente]  WITH CHECK ADD CHECK  (([Estado]=N'Vencido' OR [Estado]=N'Cancelado' OR [Estado]=N'Entregado' OR [Estado]=N'Listo' OR [Estado]=N'Preparando' OR [Estado]=N'Confirmado' OR [Estado]=N'Pendiente'))
GO
IF DB_NAME() <> N'SistemaVentasDB_InstalacionQA'
BEGIN
    THROW 51001, 'PT02: Base incorrecta. Solo se permite SistemaVentasDB_InstalacionQA.', 1;
END;
ALTER TABLE [dbo].[PedidosCliente]  WITH CHECK ADD CHECK  (([Total]>(0)))
