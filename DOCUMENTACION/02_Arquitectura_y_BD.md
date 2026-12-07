# Arquitectura y diseño técnico

La solución aplica ASP.NET Core MVC con separación de responsabilidades.

- Models: entidades y validaciones.
- Views: interfaz Razor.
- Controllers: coordinación de solicitudes.
- Services: reglas de negocio y transacciones.
- Data: acceso a SQL Server mediante Entity Framework Core.

## Entidades
Roles, Usuarios, Categorías, Productos, Clientes, Ventas, DetallesVenta, MovimientosInventario y Auditorías.

## Reglas
- Código de producto único.
- Nombre de usuario único.
- Stock nunca negativo.
- Venta y anulación dentro de transacciones.
- Anular una venta devuelve stock.
- Contraseñas con PBKDF2 + salt.
- Funciones administrativas protegidas por rol.
