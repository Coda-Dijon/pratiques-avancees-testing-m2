#!/bin/sh
# Prépare un dossier où l'IA ne voit que le métier de départ : ni nos tests, ni les énoncés, ni les corrigés.
#
#   sh histoires/09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/preparer.sh ../bouchonnois-ia
#
# Sans IA sous la main, ajoute une suite déjà générée : prompt-simple ou prompt-enrichi
#   sh histoires/09.le-test-genere-par-ia-ne-se-croit-pas-sur-parole/preparer.sh ../bouchonnois-ia prompt-simple
set -eu

dossier=${1:?"Donne le dossier à créer, hors du dépôt : sh preparer.sh ../bouchonnois-ia"}
[ ! -e "$dossier" ] || { echo "$dossier existe déjà : choisis un autre nom" >&2; exit 1; }

ici=$(cd "$(dirname "$0")" && pwd -P)
suite=${2:-}
[ -z "$suite" ] || [ -d "$ici/suites/$suite" ] || { echo "Suite inconnue : prompt-simple ou prompt-enrichi" >&2; exit 1; }

depot=$(git -C "$ici" rev-parse --show-toplevel)
depart=$(git -C "$depot" rev-parse --verify --quiet origin/main || git -C "$depot" rev-parse --verify main)

mkdir -p "$dossier"
case "$(cd "$dossier" && pwd -P)/" in
  "$(cd "$depot" && pwd -P)"/*) rmdir "$dossier"; echo "Choisis un dossier hors du dépôt : l'IA y lirait nos tests" >&2; exit 1 ;;
esac

git -C "$depot" archive "$depart" src/back/Bouchonnois src/back/Bouchonnois.Tests/Bouchonnois.Tests.csproj \
  src/back/Bouchonnois.Tests/stryker-config.json | tar -x -C "$dossier" --strip-components 2

cd "$dossier"
dotnet new sln --name Bouchonnois >/dev/null
dotnet sln add Bouchonnois Bouchonnois.Tests >/dev/null
printf 'bin/\nobj/\nStrykerOutput/\nTestResults/\n' > .gitignore
git init --quiet
git add .
git -c user.name=atelier -c user.email=atelier@localhost commit --quiet --message "Le métier, sans aucun test"

[ -z "$suite" ] || cp -R "$ici/suites/$suite/." Bouchonnois.Tests/
echo "Prêt : ouvre $(pwd)"
