# PT-03 — Pruebas de carga y rendimiento HTTP

**Proyecto:** SistemaVentasInventario  
**Curso:** Calidad de Software  
**Evidencia recopilada:** 7 de diciembre de 2026  
**Herramienta:** Grafana k6  
**Entorno:** Aplicación ASP.NET Core MVC ejecutada en `http://127.0.0.1:5311` con base de datos QA aislada `SistemaVentasDB_InstalacionQA`.

## 1. Objetivo y alcance

Medir, en un entorno local de laboratorio, el comportamiento de la ruta pública `GET /Account/Login` con cargas escalonadas de hasta **100, 250, 500 y 1.000 usuarios virtuales (VUs)**. La prueba utiliza peticiones HTTP de solo lectura y una pausa de 3 segundos entre iteraciones por VU. El escenario **no envía formularios de inicio de sesión, no crea pedidos y no modifica información**.

Un VU no equivale necesariamente a una persona real ni significa una solicitud por cada usuario exactamente al mismo instante. Los resultados se limitan al endpoint y al hardware/red local utilizados.

## 2. Configuración y criterios de aceptación

- Generador de carga: `k6 run`, ejecución local.
- Endpoint: `http://127.0.0.1:5311/Account/Login`.
- Comprobación funcional: cada respuesta HTTP debe tener estado **200**.
- Tasa de errores HTTP: **menor al 5 %**.
- Percentil 95 del tiempo de respuesta (p95): **menor de 1.500 ms**.
- Porcentaje de comprobaciones aprobadas: **mayor al 95 %**.
- Tipo de carga: incremento por etapas, mantenimiento del nivel objetivo y descenso gradual.

Estos umbrales son **criterios orientativos del ejercicio académico**, no compromisos de nivel de servicio ni indicadores de producción.

Los scripts originales se adjuntan en [`scripts/`](scripts/).

## 3. Resultados observados

| VUs máximos | Solicitudes HTTP | Errores HTTP | Checks OK | Promedio | p95 | Máximo | Solicitudes/s | Cumple los criterios |
|---:|---:|---:|---:|---:|---:|---:|---:|:---:|
| 100 | 2.018 | 0 % | 100 % | 0,94 ms | 1,50 ms | 6,10 ms | 19,77 | Sí |
| 250 | 5.690 | 0 % | 100 % | 0,89 ms | 1,32 ms | 12,77 ms | 50,59 | Sí |
| 500 | 11.382 | 0 % | 100 % | 0,91 ms | 1,45 ms | 24,36 ms | 101,05 | Sí |
| 1.000 | 22.770 | 0 % | 100 % | 1,20 ms | 1,88 ms | 189,07 ms | 202,21 | Sí |

**Total acumulado de solicitudes de las cuatro ejecuciones:** 41.860. En los registros facilitados, todas las comprobaciones pasaron y no se registraron solicitudes HTTP fallidas.

> Precisión: cada prueba reporta un número de usuarios *máximo* alcanzado en la rampa, no 100/250/500/1.000 personas que estén simultáneamente realizando compras. Los valores de solicitudes/s son tasas promedio de toda la ejecución, no capacidades máximas sostenidas garantizadas.

## 4. Evidencia gráfica

### Nivel 250 VUs

- [Configuración y umbrales](capturas/250_VUs_Configuracion.webp)
- [Resultados completos](capturas/250_VUs_Resultados.webp)

### Nivel 500 VUs

- [Configuración y umbrales](capturas/500_VUs_Configuracion.webp)
- [Resultados completos](capturas/500_VUs_Resultados.webp)

### Nivel 1.000 VUs

- [Configuración y umbrales](capturas/1000_VUs_Configuracion.webp)
- [Resultados completos](capturas/1000_VUs_Resultados.webp)

**Nota sobre los 100 VUs:** las métricas proceden del registro de PowerShell aportado previamente; no se recibió una captura adicional para ese nivel en el último conjunto de seis imágenes.

## 5. Interpretación y limitaciones

Las cuatro ejecuciones **cumplieron los umbrales definidos para la consulta HTTP de la página de inicio de sesión** en el entorno QA local. La tasa media de solicitudes pasó de aproximadamente 19,77 solicitudes/s (100 VUs) a 202,21 solicitudes/s (1.000 VUs), manteniendo un 0 % de errores reportados.

Los datos no acreditan todavía rendimiento bajo inicios de sesión autenticados, consultas de inventario, inserciones de pedidos, transacciones SQL concurrentes ni despliegues sobre una red pública. Además, la generación de carga y el servidor pueden compartir recursos del mismo equipo. Por ello, estas pruebas **no establecen una capacidad global certificada de 1.000 compradores simultáneos**.

## 6. Próximas verificaciones recomendadas

1. Probar un flujo funcional autenticado en la **base QA aislada**, con usuarios y datos de prueba, evitando la base original.
2. Preparar escenarios de lectura de catálogo y consultas a módulos con acceso a SQL Server.
3. Medir consumo de CPU, RAM y recursos de SQL Server durante la carga.
4. Repetir bajo un entorno de despliegue más representativo si se requiere estimar capacidad real.

## 7. Ejecución reproducible

```powershell
# La aplicación debe estar ejecutándose únicamente en el entorno local QA.
k6 run .\scripts\PT03_Carga_100_Usuarios_k6.js

k6 run -e TARGET_VUS=250 .\scripts\PT03_Carga_Escalonada_k6.js
k6 run -e TARGET_VUS=500 .\scripts\PT03_Carga_Escalonada_k6.js
k6 run -e TARGET_VUS=1000 .\scripts\PT03_Carga_Escalonada_k6.js
```

Los comandos se ejecutan desde la carpeta `PT03`. Antes de reutilizarlos, revisar la URL fija en los scripts y verificar que apunta únicamente al entorno QA autorizado.

**Privacidad al compartir capturas:** algunas muestran el nombre de perfil del equipo en la ruta local de archivos. Revisarlas antes de subirlas a un repositorio público; no contienen contraseñas visibles según revisión básica de las capturas aportadas.
