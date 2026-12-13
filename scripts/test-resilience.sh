#!/usr/bin/env bash
# Test de résilience : que fait TicketRush quand le prestataire de paiement tombe en panne ?
# Attendu : l'API répond en moins de 5 secondes par un 503 (« paiement indisponible, réessayez »),
# et la réservation reste en attente de paiement.
# Prérequis : docker compose up -d --build --wait
API=${BASE_URL:-http://localhost:8080}
cd "$(dirname "$0")"
ok=1
# Réserve la première place libre de catégorie 2 et affiche l'identifiant de la réservation.
reserve() {
  for seat in $(seq 151 200); do
    body=$(curl -s -X POST "$API/events/1/reservations" -H 'Content-Type: application/json' \
           -d "{\"seatId\":$seat,\"customerId\":\"resilience-$RANDOM\",\"tariff\":\"Plein\"}")
    case "$body" in *'"status":"Held"'*) echo "$body" | sed -E 's/^\{"id":"([^"]+)".*/\1/'; return ;; esac
  done
  echo "Plus de place libre en catégorie 2 : remettez la salle à zéro (POST /admin/reset)" >&2; exit 1
}
for panne in coupe muet; do
  ./panne-paiement.sh "$panne" >/dev/null
  id=$(reserve)
  result=$(curl -s -o /dev/null -m 10 -w "%{http_code} %{time_total}" -X POST "$API/reservations/$id/pay")
  code=${result% *}; time=${result#* }
  if [ "$code" = "503" ] && awk "BEGIN{exit !($time < 5)}"; then
    echo "  paiement $panne : OK (503 en ${time}s)"
  else
    echo "  paiement $panne : ÉCHEC (HTTP $code en ${time}s, attendu 503 en moins de 5 s)"; ok=0
  fi
done
./panne-paiement.sh normal >/dev/null
[ "$ok" = 1 ]
