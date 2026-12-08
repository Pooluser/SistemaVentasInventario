# PT-04: Pruebas de carga del catalogo web conectado a SQL Server

## Alcance

Aplicacion: SistemaVentasInventario (ASP.NET Core MVC).
Entorno: desarrollo local sobre Windows; `http://127.0.0.1:5311` y base aislada `SistemaVentasDB_InstalacionQA` (SQL Server local `POOL`).
Herramienta: Grafana k6, ejecuciones independientes con concurrencia maxima configurada de 25, 50, 100 y 250 usuarios virtuales.
Escenario: solicitudes GET al catalogo publico, con busqueda y paginacion de productos ficticios PT04, sin compra ni escritura durante la prueba HTTP.
Datos iniciales: 60 productos ficticios y 60 movimientos de inventario de preparacion, insertados previamente en la base QA (ver archivo SQL).

## Resultados observados

| Usuarios virtuales maximos | Solicitudes HTTP | Comprobaciones correctas | Errores HTTP | Promedio | p95 | Maximo | Solicitudes/s |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 25 | 1.034 | 2.068/2.068 | 0 % | 4,36 ms | 7,03 ms | 46,72 ms | 14,65 |
| 50 | 2.109 | 4.218/4.218 | 0 % | 4,10 ms | 9,96 ms | 27,68 ms | 29,96 |
| 100 | 4.198 | 8.396/8.396 | 0 % | 3,90 ms | 5,56 ms | 34,48 ms | 59,33 |
| 250 | 10.531 | 21.062/21.062 | 0 % | 3,71 ms | 5,42 ms | 29,56 ms | 148,74 |

**Total en cuatro ejecuciones:** 17.872 solicitudes HTTP, 35.744 comprobaciones satisfechas, 0 solicitudes HTTP fallidas registradas.

**Criterios del script:** tasa de solicitudes fallidas < 5 %; p95 < 1.500 ms; checks correctos > 95 %. Los cuatro niveles cumplieron esos umbrales.

Checks por cada solicitud: (1) respuesta HTTP 200 sin redireccion; (2) HTML contiene el encabezado del catalogo y productos ficticios PT04.

## Procedimiento de reproduccion (solo QA local)

1. Ejecutar el SQL de `datos/` **solo en la base aislada** `SistemaVentasDB_InstalacionQA`; ya se ejecuto para estas evidencias. El script contiene validaciones de destino y evita duplicar codigos de prueba. NO ejecutarlo en otras bases.
2. Ejecutar el aplicativo conectado a esa misma base, escuchando en `http://127.0.0.1:5311`.
3. Colocar `scripts/PT04_Catalogo_SQL_k6.js` en una ruta local y ejecutar, por ejemplo:

   ```powershell
   k6 run -e TARGET_VUS=25 .\PT04_Catalogo_SQL_k6.js
   k6 run -e TARGET_VUS=50 .\PT04_Catalogo_SQL_k6.js
   k6 run -e TARGET_VUS=100 .\PT04_Catalogo_SQL_k6.js
   k6 run -e TARGET_VUS=250 .\PT04_Catalogo_SQL_k6.js
   ```

4. Revisar el resumen de k6 al terminar cada ejecucion. Si se observa saturacion local, interrumpir con Ctrl+C.

## Interpretacion y limitaciones

- Los valores representan usuarios **virtuales** y concurrencia maxima configurada; NO son personas reales, logins ni compras simultaneas.
- La prueba usa GET publico y valida el contenido renderizado; el controlador utiliza EF Core y consulta entidades del catalogo. **No mide de manera aislada cada consulta SQL ni prueba que cada respuesta haya ido a disco:** puede haber cache a distintos niveles.
- La duracion de carga es 1 min 10 s con varias etapas; no constituye una prueba de resistencia prolongada a 250 usuarios sostenidos.
- Los valores corresponden a equipo y servidor locales en modo Development, con 60 productos ficticios; no se deben extrapolar como capacidad de produccion.
- No se registraron aqui mediciones separadas de CPU, RAM, SQL waits, bloqueos o transacciones de escritura.
- En modo Desarrollo o durante pruebas con k6, valores muy bajos pueden reflejar un cache caliente y baja latencia de loopback; es necesario complementar con escenarios de pedidos, consultas autenticadas e instrumentacion SQL.
- Las capturas corresponden a evidencia del entorno local y pueden mostrar el nombre de la cuenta Windows en rutas. Revisar antes de subir a un repositorio publico.

## Evidencias incluidas

- `capturas/`: 10 imagenes (preparacion de datos, catalogo web y configuracion/resultados de las cuatro cargas).
- `metricas_PT04.csv`: transcripcion de las metricas observadas en las capturas.
- `scripts/PT04_Catalogo_SQL_k6.js`: version con limite de 250 VUs que se utilizo en la ultima ejecucion.
- `datos/PT04_Datos_Ficticios_InstalacionQA.sql`: datos ficticios creados previamente para probar el catalogo.

## Estado

PT-04 finalizada como **prueba local de carga de lectura del catalogo**; los cuatro escenarios cumplen los umbrales definidos. El informe final de Calidad de Software se actualizara solamente previa autorizacion del responsable.
