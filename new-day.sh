#!/usr/bin/env bash
# Creates the class and test for a new day. Usage: ./new-day.sh 2
set -euo pipefail
cd "$(dirname "$0")"

day=${1:?Usage: ./new-day.sh <day>}
dd=$(printf "%02d" "$day")
src="src/AdventOfCode/Days/Day$dd.cs"
test="tests/AdventOfCode.Tests/Days/Day${dd}Tests.cs"

[[ -e "$src" ]] && { echo "$src already exists"; exit 1; }

sed -e "s/Day01/Day$dd/g" -e "s/Day => 1;/Day => $day;/" src/AdventOfCode/Days/Day01.cs > "$src"
sed -e "s/Day01/Day$dd/g" tests/AdventOfCode.Tests/Days/Day01Tests.cs > "$test"
touch "src/AdventOfCode/Inputs/day$dd.sample.txt"

echo "Created: $src"
echo "Created: $test"
echo "Created: src/AdventOfCode/Inputs/day$dd.sample.txt (paste the example there)"
