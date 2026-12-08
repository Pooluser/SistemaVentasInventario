// PT-03: Prueba controlada de carga HTTP - SistemaVentasInventario
// Entorno: solo la instalacion local QA en 127.0.0.1:5311
// Objetivo: hasta 100 usuarios virtuales concurrentes consultando la pagina de inicio de sesion.
// Esta prueba no envia formularios, no inicia sesion y no modifica registros.
// Una VU representa un usuario virtual que repite peticiones; no equivale a una persona real.

import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
  discardResponseBodies: true,
  scenarios: {
    carga_100_usuarios: {
      executor: 'ramping-vus',
      startVUs: 0,
      gracefulRampDown: '5s',
      stages: [
        { duration: '15s', target: 10 },
        { duration: '20s', target: 50 },
        { duration: '20s', target: 100 },
        { duration: '30s', target: 100 },
        { duration: '15s', target: 0 },
      ],
    },
  },
  // Criterios orientativos para esta practica academica; no son requisitos contractuales.
  thresholds: {
    http_req_failed: ['rate<0.05'],
    http_req_duration: ['p(95)<1500'],
    checks: ['rate>0.95'],
  },
};

export default function () {
  const respuesta = http.get('http://127.0.0.1:5311/Account/Login', {
    tags: { prueba: 'PT-03', pagina: 'login' },
    timeout: '10s',
  });

  check(respuesta, {
    'inicio de sesion responde HTTP 200': (r) => r.status === 200,
  });

  // Simula una pausa humana para no generar solicitudes sin descanso.
  sleep(3);
}
