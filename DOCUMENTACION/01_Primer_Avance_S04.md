# Primer avance del proyecto académico

## 1. Título

**Desarrollo de un Sistema Web de Ventas e Inventario para la Gestión Comercial mediante ASP.NET Core MVC y SQL Server 2022**

## 2. Breve contexto del negocio o empresa

El proyecto considera como caso de estudio una empresa comercial minorista que compra productos, los almacena y posteriormente los vende a sus clientes. La operación requiere conocer la disponibilidad de productos, registrar ventas, mantener datos de clientes y controlar los movimientos de inventario.

El sistema propuesto centraliza estas actividades en una aplicación web y permite que usuarios autorizados trabajen desde una interfaz unificada.

## 3. Realidad problemática

Cuando el registro de ventas e inventario se realiza de forma manual o mediante archivos independientes pueden presentarse diferencias entre el stock real y registrado, duplicidad o pérdida de información, demora para consultar ventas, poca trazabilidad de movimientos y ausencia de controles de acceso.

El sistema busca reducir estos problemas mediante una base de datos centralizada, validaciones de negocio, roles y registro automático de movimientos.

## 4. Objetivo general

Desarrollar un sistema web de ventas e inventario que permita gestionar productos, clientes, usuarios, existencias y ventas, manteniendo trazabilidad y seguridad de acceso.

## 5. Requerimientos funcionales

| ID | Requerimiento |
|---|---|
| RF-01 | El sistema permitirá iniciar sesión con usuario y contraseña. |
| RF-02 | El sistema restringirá opciones según el rol. |
| RF-03 | El administrador podrá gestionar usuarios. |
| RF-04 | El administrador podrá gestionar categorías. |
| RF-05 | El administrador podrá registrar y editar productos. |
| RF-06 | El sistema permitirá buscar productos. |
| RF-07 | El sistema permitirá gestionar clientes. |
| RF-08 | El administrador podrá registrar entradas de inventario. |
| RF-09 | El sistema registrará entradas y salidas en un historial. |
| RF-10 | El usuario podrá registrar una venta con uno o varios productos. |
| RF-11 | El sistema validará el stock antes de confirmar una venta. |
| RF-12 | El sistema descontará automáticamente el stock al vender. |
| RF-13 | El administrador podrá anular una venta y reponer el stock. |
| RF-14 | El sistema mostrará indicadores en un dashboard. |
| RF-15 | El sistema permitirá consultar ventas por fechas. |
| RF-16 | El sistema mostrará productos bajo stock. |
| RF-17 | El sistema registrará operaciones relevantes en auditoría. |
| RF-18 | El usuario podrá cerrar su sesión. |

## 6. Requerimientos no funcionales

| ID | Requerimiento |
|---|---|
| RNF-01 | Interfaz web responsive compatible con navegadores modernos. |
| RNF-02 | Las contraseñas no se almacenarán en texto plano. |
| RNF-03 | Las operaciones que modifican stock usarán transacciones. |
| RNF-04 | Los módulos administrativos requerirán rol Administrador. |
| RNF-05 | La interfaz mantendrá navegación y mensajes consistentes. |
| RNF-06 | La BD aplicará claves, restricciones e índices. |
| RNF-07 | El código seguirá el patrón MVC. |
| RNF-08 | El sistema registrará auditoría de acciones relevantes. |
| RNF-09 | La solución utilizará .NET 8 y SQL Server 2022. |
| RNF-10 | El sistema no permitirá stock negativo por una venta. |

## 7. Actores

**Administrador:** gestiona usuarios, categorías, productos, inventario, ventas y reportes.

**Vendedor:** consulta productos, gestiona clientes, registra ventas y consulta información operativa.

## 8. Modelo de casos de uso

```mermaid
flowchart LR
A[Administrador]
V[Vendedor]
UC1((Iniciar sesión))
UC2((Gestionar usuarios))
UC3((Gestionar categorías))
UC4((Gestionar productos))
UC5((Gestionar clientes))
UC6((Registrar entrada))
UC7((Consultar inventario))
UC8((Registrar venta))
UC9((Anular venta))
UC10((Consultar reportes))
UC11((Cerrar sesión))
A --- UC1
V --- UC1
A --- UC2
A --- UC3
A --- UC4
A --- UC5
V --- UC5
A --- UC6
A --- UC7
V --- UC7
A --- UC8
V --- UC8
A --- UC9
A --- UC10
V --- UC10
A --- UC11
V --- UC11
```

## 9. Casos de uso principales

### CU-01: Iniciar sesión
Actor: Administrador / Vendedor.  
Precondición: usuario registrado y activo.  
Flujo: ingresa credenciales, el sistema valida y crea la sesión.  
Alternativo: credenciales inválidas, acceso rechazado.  
Postcondición: usuario autenticado.

### CU-02: Registrar venta
Actor: Administrador / Vendedor.  
Precondición: sesión activa y productos disponibles.  
Flujo: selecciona cliente, agrega productos y cantidades, el sistema valida stock, registra venta, detalle y movimientos, y descuenta existencias.  
Alternativo: stock insuficiente; la transacción no se confirma.  
Postcondición: venta e inventario actualizados.

### CU-03: Registrar entrada de inventario
Actor: Administrador.  
Precondición: producto activo.  
Flujo: selecciona producto, cantidad y motivo; se incrementa el stock y se registra el movimiento.  
Postcondición: stock actualizado.

### CU-04: Anular venta
Actor: Administrador.  
Precondición: venta en estado Registrada.  
Flujo: se solicita anulación, se repone stock y la venta cambia a Anulada.  
Postcondición: existencias restituidas.

## 10. Prototipos implementados

Las siguientes vistas del propio sistema sirven como prototipos funcionales:

- `Views/Account/Login.cshtml`
- `Views/Home/Index.cshtml`
- `Views/Productos/Index.cshtml`
- `Views/Ventas/Create.cshtml`
- `Views/Inventario/Index.cshtml`
- `Views/Reportes/Ventas.cshtml`
