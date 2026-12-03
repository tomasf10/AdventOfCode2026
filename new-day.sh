#!/usr/bin/env bash
# Creates the class and test for a new day. Usage: ./new-day.sh 2
set -euo pipefail
cd "$(dirname "$0")"

day=${1:?Usage: ./new-day.sh <day>}
dd=$(printf "%02d" "$day")
src="src/AdventOfCode/Days/Day$dd.cs"
test="tests/AdventOfCode.Tests/Days/Day${dd}Tests.cs"

[[ -e "$src" ]] && { echo "$src already exists"; exit 1; }
[[ -e "$test" ]] && { echo "$test already exists"; exit 1; }

sed -e "s/__DD__/$dd/g" -e "s/__DAY__/$day/g" templates/Day.cs.template > "$src"
sed -e "s/__DD__/$dd/g" -e "s/__DAY__/$day/g" templates/DayTests.cs.template > "$test"
touch "src/AdventOfCode/Inputs/day$dd.sample.txt"

echo "Created: $src"
echo "Created: $test"
echo "Created: src/AdventOfCode/Inputs/day$dd.sample.txt (paste the example there)"
