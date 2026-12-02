#!/usr/bin/env bash
# Crea la clase y el test para un día nuevo. Uso: ./new-day.sh 2
set -euo pipefail
cd "$(dirname "$0")"

day=${1:?Uso: ./new-day.sh <día>}
dd=$(printf "%02d" "$day")
src="src/AdventOfCode/Days/Day$dd.cs"
test="tests/AdventOfCode.Tests/Days/Day${dd}Tests.cs"

[[ -e "$src" ]] && { echo "Ya existe $src"; exit 1; }

sed -e "s/Day01/Day$dd/g" -e "s/Day => 1;/Day => $day;/" src/AdventOfCode/Days/Day01.cs > "$src"
sed -e "s/Day01/Day$dd/g" tests/AdventOfCode.Tests/Days/Day01Tests.cs > "$test"
touch "src/AdventOfCode/Inputs/day$dd.sample.txt"

echo "Creado: $src"
echo "Creado: $test"
echo "Creado: src/AdventOfCode/Inputs/day$dd.sample.txt (pegá el ejemplo ahí)"
