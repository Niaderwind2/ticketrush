// TP 6, étape 3 : le parcours complet d'un fan.
// Chaque fan consulte le plan de salle, choisit une place libre, la réserve, puis paie.
// À vous : compléter les deux TODO, puis choisir et justifier les seuils.
//
// Attention : il n'y a que 200 places. Au bout de quelques secondes, la salle est pleine :
// le fan ne trouve plus de place libre, ou se la fait prendre (409). C'est normal, pas une erreur.
// Avant chaque lancement : curl -X POST http://localhost:8080/admin/reset
import http from 'k6/http';
import { check, sleep } from 'k6';

const BASE_URL = __ENV.BASE_URL || 'http://localhost:8080';
const EVENT_ID = 1;

export const options = {
  vus: 100,
  duration: '20s',
  thresholds: {
    // TODO 2 : vos seuils, un par étape du parcours, chacun avec une phrase qui le justifie.
    // Exemple de syntaxe : 'http_req_duration{name:plan}': ['p(95)<300'],
  },
};

// 409 (place prise entre-temps) est une réponse normale.
http.setResponseCallback(http.expectedStatuses(200, 201, 409));

export default function () {
  const plan = http.get(`${BASE_URL}/events/${EVENT_ID}/seats`, { tags: { name: 'plan' } });
  check(plan, { 'plan affiché': (r) => r.status === 200 });
  const libres = plan.json().filter((s) => !s.taken);
  if (libres.length === 0) { sleep(1); return; } // salle pleine : le fan repart
  const seat = libres[Math.floor(Math.random() * libres.length)];
  const customerId = `fan-${__VU}-${__ITER}`;

  // TODO 1 : réserver la place (POST /events/1/reservations, corps { seatId, customerId, tariff: 'Plein' },
  // étiquette name: 'reservation'), puis, si la réponse est 201, payer (POST /reservations/{id}/pay,
  // étiquette name: 'paiement'). L'identifiant de la réservation est dans res.json().id.
}
