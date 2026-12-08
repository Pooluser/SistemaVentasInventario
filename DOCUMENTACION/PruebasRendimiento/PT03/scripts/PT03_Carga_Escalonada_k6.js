// PT-03: Prueba de carga ESCALONADA del portal (solo lectura)
// Entorno exclusivo: http://127.0.0.1:5311 (instalacion QA local)
// NO envia formularios, NO inicia sesion, NO modifica productos ni pedidos.
// Ejecutar primero con TARGET_VUS=250, despues 500 y solo si estable 1000.
// Usuarios virtuales (VUs) no equivalen a personas reales.

import http from 'k6/http';
import { check, sleep } from 'k6';

const target = Number(__ENV.TARGET_VUS || '250');
if (![250, 500, 1000].includes(target)) {
  throw new Error('TARGET_VUS debe ser 250, 500 o 1000.');
}

export const options = {
  discardResponseBodies: true,
  scenarios: {
    pt03_carga_escalonada: {
      executor: 'ramping-vus',
      startVUs: 0,
      gracefulRampDown: '5s',
      stages: [
        { duration: '15s', target: Math.round(target * 0.25) },
        { duration: '20s', target: Math.round(target * 0.50) },
        { duration: '20s', target: Math.round(target * 0.75) },
        { duration: '20s', target },
        { duration: '20s', target },
        { duration: '15s', target: 0 },
      ],
    },
  },
  thresholds: {
    http_req_failed: [{ threshold: 'rate<0.05', abortOnFail: true, delayAbortEval: '30s' }],
    http_req_duration: ['p(95)<1500'],
    checks: ['rate>0.95'],
  },
};

export default function () {
  const r = http.get('http://127.0.0.1:5311/Account/Login', {
    tags: { prueba: 'PT03', destino: 'login-qa' },
    timeout: '10s',
  });
  check(r, { 'GET /Account/Login responde HTTP 200': (res) => res.status === 200 });
  sleep(3);
}
