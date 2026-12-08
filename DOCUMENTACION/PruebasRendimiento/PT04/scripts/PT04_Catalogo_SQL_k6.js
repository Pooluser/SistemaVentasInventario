// PT-04 - PRUEBA DE CARGA DE CONSULTAS SQL: catalogo publico.
// Codigo inspeccionado: PortalController.Index usa consultas EF Core a
// Productos y Categorias (CountAsync/ToListAsync).
// SOLO GET: no hace login, no compra, no cambia productos ni stock.
// DESTINO FIJO: QA LOCAL http://127.0.0.1:5311
// REQUISITO: ejecutar primero PT04_Datos_Ficticios_InstalacionQA.sql
//            sobre la BASE AISLADA SistemaVentasDB_InstalacionQA.

import http from 'k6/http';
import { check, sleep } from 'k6';

const VUS = Number(__ENV.TARGET_VUS || '25');
if (![10, 25, 50, 100, 250].includes(VUS)) {
  throw new Error('PT04: TARGET_VUS permitido: 10, 25, 50, 100 o 250.');
}

const BASE = 'http://127.0.0.1:5311';

export const options = {
  discardResponseBodies: false, // Necesario para validar el HTML real del catalogo.
  scenarios: {
    pt04_catalogo_sql_qa: {
      executor: 'ramping-vus',
      startVUs: 0,
      gracefulRampDown: '5s',
      stages: [
        { duration: '10s', target: Math.max(1, Math.round(VUS * 0.25)) },
        { duration: '15s', target: Math.max(1, Math.round(VUS * 0.5)) },
        { duration: '20s', target: VUS },
        { duration: '15s', target: VUS },
        { duration: '10s', target: 0 },
      ],
    },
  },
  thresholds: {
    http_req_failed: [{ threshold: 'rate<0.05', abortOnFail: true, delayAbortEval: '20s' }],
    http_req_duration: ['p(95)<1500'],
    checks: ['rate>0.95'],
  },
};

const rutas = [
  '/Portal/Index?buscar=PT04',
  '/Portal/Index?buscar=PT04&pagina=2',
  '/Portal/Index?buscar=PT04-0001',
];

export default function () {
  const ruta = rutas[(__VU + __ITER) % rutas.length];
  const respuesta = http.get(BASE + ruta, {
    timeout: '10s',
    redirects: 0, // Un 302 al login NO cuenta como consulta de catalogo correcta.
    tags: { caso: 'PT04_catalogo_SQL_QA', ruta_catalogo: ruta },
  });

  check(respuesta, {
    'catalogo devuelve HTTP 200 (sin redireccion)': r => r.status === 200,
    'HTML muestra catalogo y productos ficticios PT04': r =>
      r.status === 200 &&
      typeof r.body === 'string' &&
      r.body.includes('Nuestros productos') &&
      r.body.includes('Producto QA PT04'),
  });
  sleep(1);
}
