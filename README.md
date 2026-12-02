# Advent of Code 2026 — C# / .NET 8

## Estructura

```
src/AdventOfCode/
  Core/ISolution.cs        contrato de cada día (Part1 / Part2)
  Core/InputProvider.cs    lee Inputs/dayXX.txt o lo descarga con AOC_SESSION
  Core/Extensions.cs       helpers: Lines(), Blocks(), Grid(), Ints(), Longs(), Point
  Days/DayXX.cs            soluciones (se descubren solas por reflexión)
  Inputs/                  inputs (ignorados por git)
tests/AdventOfCode.Tests/  tests xUnit con los ejemplos del enunciado
```

## Uso

```bash
./new-day.sh 2                                   # crea Day02.cs, su test y day02.sample.txt
dotnet run --project src/AdventOfCode            # corre el último día implementado
dotnet run --project src/AdventOfCode -- 2       # corre el día 2
dotnet run --project src/AdventOfCode -- 2 sample   # usa Inputs/day02.sample.txt
dotnet run --project src/AdventOfCode -- all     # corre todos
dotnet test                                      # corre los tests
```

Para soluciones pesadas, usar `-c Release`.

## Inputs

Pegá tu input en `src/AdventOfCode/Inputs/dayXX.txt`, o exportá la cookie `session`
de adventofcode.com y se descarga automáticamente la primera vez:

```bash
export AOC_SESSION=tu_cookie_de_sesion
```
