# PT-06 — Seguridad y control de acceso (entorno QA)

## Objetivo
Evaluar acceso sin autenticación, respuesta ante POST sin token antifalsificación y restricciones de autorización en la sesión de un usuario de rol Vendedor.

## Entorno
- Aplicación: SistemaVentasInventario — Mi Tienda, Callao.
- URL local: `http://127.0.0.1:5311`.
- Base de datos QA utilizada para la aplicación: `SistemaVentasDB_InstalacionQA`.
- Herramienta de comprobación automática: Windows PowerShell (script incluido).
- Comprobación manual: navegador con sesión autenticada de Vendedor.

## Resultado A — Sin sesión
- **15 de 15 comprobaciones aprobadas** en la ejecución corregida.
- Dos páginas públicas devolvieron HTTP 200.
- Doce rutas privadas devolvieron HTTP 302 a inicio de sesión.
- Un POST vacío a login, sin token antifalsificación, devolvió HTTP 400.
- Se utilizó la ruta correcta del reporte: `/Reportes/Ventas`. Una ejecución previa con `/Reportes/Index` produjo un 404 por ruta incorrecta del script y fue reemplazada por la ejecución corregida.

## Resultado B — Sesión Vendedor
- Inicio de sesión: satisfactorio; la interfaz muestra el rol Vendedor.
- Acceso directo a `/Usuarios/Index`: página **Acceso restringido**. No se midió el código HTTP final de esta página en la comprobación manual.
- `/Ventas/Index`: página accesible, con ventas de QA.
- `/Productos/Index`: página accesible, con catálogo de QA.
- `/Reportes/Ventas`: página accesible, con datos de ventas de QA.

## Interpretación y límites
Las comprobaciones respaldan la protección de las rutas ensayadas frente a visitantes sin sesión y la denegación de la administración de usuarios a un Vendedor en el escenario manual. No constituyen auditoría de seguridad integral ni garantizan ausencia de vulnerabilidades. No se probaron ataques de inyección, sesiones robadas, enumeración de usuarios, CSRF con sesión autenticada, ni todos los roles y endpoints de modificación.

## Evidencia
- `capturas/01_...`: salida automatizada 15/15.
- `capturas/02_...`: sesión Vendedor.
- `capturas/03_...`: denegación de Usuarios.
- `capturas/04_...`, `05_...`, `06_...`: Ventas, Productos y Reportes accesibles.
- `resultados_consolidados_PT06.csv`: transcripción estructurada de los estados observados en capturas. **No es una exportación original de PowerShell**. Los CSV originales generados localmente por el script pueden conservarse por separado.
- `scripts/PT06_SinSesion.ps1`: script corregido usado como referencia de ejecución.

## Privacidad y publicación
Revisar las capturas antes de publicarlas: pueden aparecer el nombre local de usuario de Windows, nombres ficticios de QA y rutas del equipo. No incluir contraseñas, tokens de sesión, cookies ni connection strings secretos. Al terminar las pruebas, deshabilitar o cambiar la contraseña de la cuenta Vendedor QA, especialmente si se eligió una clave simple.

## Registro
Documentación basada en capturas proporcionadas en esta conversación. Este paquete no modifica el aplicativo ni el informe académico final.
