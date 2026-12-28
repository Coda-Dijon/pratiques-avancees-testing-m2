#!/usr/bin/env bash
# Écrit en Markdown le score de chaque page et le lien vers le rapport complet
set -euo pipefail
rapport="$1" lien="$2" minimum="$3"

echo "### 🌱 EcoIndex"
if [ ! -f "$rapport" ]; then
  echo "Aucun rapport : l'analyse n'est pas allée au bout."
  exit 0
fi

echo "| Page | EcoIndex | Note |"
echo "|---|---|---|"
perl -0777 -ne 'print "| $1 | $2 | $3 |\n" while /<a href="[^"]+\.html">([^<]+)<\/a>.*?(\d+)&nbsp;<span class="grade[^>]*>(\w)/gs' "$rapport"
echo
echo "Minimum accepté : $minimum sur 100."
if [ -n "$lien" ]; then
  echo
  echo "**[Télécharger le rapport complet]($lien)**, puis ouvrir \`results.html\`."
fi
