# PT-06 — Validación complementaria de autorización por roles

**No incluida en la prueba automática sin sesión.** Esta fase requiere sesiones reales en la base de pruebas `SistemaVentasDB_InstalacionQA` y comprobación manual de respuestas. No publicar claves ni cookies.

## Preparación

1. Iniciar la aplicación conectada **solo** a la base QA.
2. En una ventana normal del navegador, iniciar sesión como **Administrador** con la cuenta QA existente.
3. Ir a `http://127.0.0.1:5311/Usuarios/Create` y crear un usuario de prueba con rol **Vendedor**, si aún no existe. Usar una contraseña nueva creada por ti; no incluirla en capturas ni archivos del repositorio.
4. Abrir **una ventana de incógnito**, iniciar sesión como Vendedor y usar esa ventana para la tabla siguiente.

## Casos por rol Vendedor

| Código | Dirección local | Resultado esperado |
|---|---|---|
| PT06-R01 | `/Ventas/Index` | Pantalla de ventas accesible |
| PT06-R02 | `/Inventario/Index` | Consulta de inventario accesible |
| PT06-R03 | `/Usuarios/Index` | Acceso denegado (página de denegación) |
| PT06-R04 | `/Categorias/Index` | Acceso denegado |
| PT06-R05 | `/Productos/Create` | Acceso denegado |
| PT06-R06 | `/PortalGestion/Cuentas` | Acceso denegado |

## Casos por rol Administrador

| Código | Dirección local | Resultado esperado |
|---|---|---|
| PT06-R07 | `/Usuarios/Index` | Pantalla de usuarios accesible |
| PT06-R08 | `/Productos/Create` | Formulario de registro accesible |

Para registrar evidencia basta una captura del acceso permitido y otra del denegado **sin mostrar contraseñas**, y una tabla con resultado observado y fecha. No crear ventas, modificar productos ni intentar el POST de anulación para esta fase.

**Base de diseño de las expectativas:** atributos `[Authorize]` de los controladores `Usuarios`, `Ventas`, `Inventario`, `Productos`, `Categorias` y `PortalGestion` del código entregado. Las comprobaciones están **pendientes** hasta que se ejecuten realmente.
