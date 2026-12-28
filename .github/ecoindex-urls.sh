#!/usr/bin/env bash
# Démarre une partie, puis écrit la liste des pages à mesurer
set -euo pipefail
site="$1"

partie='{"terrain":{"nom":"Pitibon sur Sauldre","nbGalinettes":3},"chasseurs":[{"nom":"Dédé","nbBalles":20},{"nom":"Bernard","nbBalles":8}]}'
id=$(curl --silent --show-error --fail --retry 30 --retry-delay 2 --retry-all-errors \
  --header 'Content-Type: application/json' --data "$partie" "$site/api/parties" | jq --raw-output .id)

cat <<YAML
- name: 'Les parties'
  url: '$site/'
- name: 'Démarrer une partie'
  url: '$site/demarrer'
- name: 'Partie en cours'
  url: '$site/parties/$id'
YAML
