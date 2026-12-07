# Plan básico de pruebas

| Caso | Escenario | Resultado esperado |
|---|---|---|
| CP-01 | Login válido | Acceso al dashboard |
| CP-02 | Login inválido | Mensaje de error |
| CP-03 | Vendedor intenta abrir Usuarios | Acceso denegado |
| CP-04 | Producto con código repetido | Registro rechazado |
| CP-05 | Venta con stock suficiente | Venta y descuento de stock |
| CP-06 | Venta con stock insuficiente | Operación rechazada sin alterar stock |
| CP-07 | Anular venta | Reposición de stock |
| CP-08 | Anular venta ya anulada | Operación rechazada |
| CP-09 | Entrada de inventario | Stock aumentado y movimiento registrado |
| CP-10 | Reporte bajo stock | Lista de productos con stock <= mínimo |
