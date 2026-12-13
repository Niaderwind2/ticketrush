#!/usr/bin/env bash
# Test de résilience : que fait TicketRush quand le prestataire de paiement tombe en panne ?
# Attendu : l'API répond en moins de 5 secondes par un 503 (« paiement indisponible, réessayez »),
# et la réservation reste en attente de paiement.
# Prérequis : docker compose up -d --build --wait
API=${BASE_URL:-http://localhost:8080}
cd "$(dirname "$0")"
# Le test part d'une base vide : il ne dépend ni de vos essais précédents, ni du TP 6.
curl -s -X POST "$API/admin/reset" >/dev/null || { echo "  L'API ne répond pas sur $API : lancez d'abord docker compose up -d --build --wait"; exit 1; }
ok=1
seat=190
for panne in coupe muet; do
  ./panne-paiement.sh "$panne" >/dev/null
  seat=$((seat + 1))
  id=$(curl -s -X POST "$API/events/1/reservations" -H 'Content-Type: application/json' \
       -d "{\"seatId\":$seat,\"customerId\":\"resilience-$seat-$RANDOM\",\"tariff\":\"Plein\"}" | sed -E 's/.*"id":"([^"]+)".*/\1/')
  if [ -z "$id" ] || [ "${#id}" -ne 36 ]; then
    echo "  paiement $panne : la réservation de la place $seat a échoué, le test n'a pas pu payer"; ok=0; continue
  fi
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
