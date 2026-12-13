#!/usr/bin/env bash
# Simule une panne du prestataire de paiement, grâce à Toxiproxy (TP résilience).
#   ./scripts/panne-paiement.sh lent     le prestataire répond en 8 secondes
#   ./scripts/panne-paiement.sh coupe    la connexion est coupée net
#   ./scripts/panne-paiement.sh muet     le prestataire ne répond plus du tout
#   ./scripts/panne-paiement.sh normal   on retire toutes les pannes
set -e
API=http://localhost:8474/proxies/paiement/toxics
for t in lent coupe muet; do curl -s -o /dev/null -X DELETE "$API/$t"; done
case "$1" in
  lent)   curl -s -o /dev/null -X POST "$API" -d '{"name":"lent","type":"latency","stream":"downstream","attributes":{"latency":8000}}' ;;
  coupe)  curl -s -o /dev/null -X POST "$API" -d '{"name":"coupe","type":"reset_peer","stream":"downstream","attributes":{"timeout":0}}' ;;
  muet)   curl -s -o /dev/null -X POST "$API" -d '{"name":"muet","type":"timeout","stream":"downstream","attributes":{"timeout":0}}' ;;
  normal) ;;
  *) echo "Usage : $0 lent|coupe|muet|normal"; exit 1 ;;
esac
echo "Paiement : $1"
