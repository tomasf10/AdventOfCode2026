# Advent of Code 2026 — C# / .NET 8

Todos los comandos se ejecutan desde la raíz del proyecto (la carpeta `AdventOfCode2026`).

## Estructura

```
src/AdventOfCode/
  Core/ISolution.cs        contrato de cada día (Part1 / Part2)
  Core/InputProvider.cs    lee Inputs/dayXX.txt o lo descarga con AOC_SESSION
  Core/Extensions.cs       helpers: Lines(), Blocks(), Grid(), Ints(), Longs(), Point
  Days/DayXX.cs            ← ACÁ ESCRIBÍS LAS SOLUCIONES
  Inputs/                  ← ACÁ VAN LOS INPUTS (ignorados por git)
tests/AdventOfCode.Tests/
  Days/DayXXTests.cs       tests con el ejemplo del enunciado
```

---

## Paso a paso para resolver un día

El ejemplo usa el día 2. Para el día 1 saltá el paso 1, porque `Day01.cs` ya existe.

### 1. Crear los archivos del día

```bash
./new-day.sh 2
```

Crea tres archivos:

| Archivo | Para qué sirve |
|---|---|
| `src/AdventOfCode/Days/Day02.cs` | tu solución |
| `tests/AdventOfCode.Tests/Days/Day02Tests.cs` | test con el ejemplo |
| `src/AdventOfCode/Inputs/day02.sample.txt` | el ejemplo del enunciado |

### 2. Poner el input

Hay dos inputs distintos:

**a) El ejemplo del enunciado**: es el bloque de texto chico que aparece en la página del problema.
Copialo y pegalo tal cual en:

```
src/AdventOfCode/Inputs/day02.sample.txt
```

**b) Tu input real**: abrí `https://adventofcode.com/2026/day/2/input`, copiá todo
(`Cmd+A`, `Cmd+C`) y pegalo en un archivo nuevo:

```
src/AdventOfCode/Inputs/day02.txt
```

> El nombre lleva dos dígitos: `day02.txt`, no `day2.txt`.

También podés hacer que el input real se descargue solo (ver [Descarga automática](#descarga-automática-del-input-opcional)).

### 3. Escribir la solución

Abrí `src/AdventOfCode/Days/Day02.cs`:

```csharp
public class Day02 : ISolution
{
    public int Day => 2;

    public object Part1(string input)
    {
        var lines = input.Lines();          // input = contenido del .txt, sin el salto final
        throw new NotImplementedException();
    }

    public object Part2(string input)
    {
        throw new NotImplementedException();
    }
}
```

- `input` trae el archivo completo como `string`.
- Devolvé el resultado con `return`, sea `int`, `long` o `string`.
- Mientras una parte tenga el `throw new NotImplementedException()`, el programa la muestra como "(sin implementar)".

Helpers disponibles (en `Core/Extensions.cs`):

```csharp
input.Lines()     // string[] con una línea por elemento
input.Blocks()    // string[] de bloques separados por línea en blanco
input.Grid()      // char[][] para mapas o grillas
"a=3, b=-4".Ints()  // int[] { 3, -4 } (también existe Longs())
new Point(x, y)   // con +, -, Manhattan, TurnLeft/Right, Point.Cardinal, InBounds(grid)
```

### 4. Probar con el ejemplo

```bash
dotnet run --project src/AdventOfCode -- 2 sample
```

Usa `day02.sample.txt`. Compará lo que imprime con la respuesta del ejemplo en el enunciado.

### 5. Correr con tu input real

```bash
dotnet run --project src/AdventOfCode -- 2
```

Salida:

```
== Day 02
  Part 1: 12345                (1.23 ms)
  Part 2: (sin implementar)
```

Copiá el número en la página de AoC y enviálo. Después aparece la parte 2: implementá `Part2`
en el mismo archivo y repetí los pasos 4 y 5.

> **La parte 2 usa el mismo input que la parte 1**, así que no hay que agregar nada: `day02.txt`
> sirve para las dos. Si el enunciado de la parte 2 trae un ejemplo distinto, guardalo en
> `day02.sample2.txt` y corrélo con `dotnet run --project src/AdventOfCode -- 2 sample2`.

> Si la solución tarda mucho, corréla en modo Release:
> `dotnet run -c Release --project src/AdventOfCode -- 2`

### 6. (Opcional) Dejar un test

En `tests/AdventOfCode.Tests/Days/Day02Tests.cs`:

1. Reemplazá `TODO` por el ejemplo del enunciado.
2. Cambiá `"0"` por la respuesta esperada.
3. Borrá el `(Skip = "...")` del `[Fact]`.

```bash
dotnet test
```

Así, si después refactorizás, sabés que no rompiste nada.

---

## Comandos útiles

```bash
dotnet run --project src/AdventOfCode               # último día implementado
dotnet run --project src/AdventOfCode -- 5          # día 5 con input real
dotnet run --project src/AdventOfCode -- 5 sample   # día 5 con day05.sample.txt
dotnet run --project src/AdventOfCode -- all        # todos los días
dotnet test                                         # todos los tests
```

El segundo argumento elige el archivo: `-- 5 foo` lee `Inputs/day05.foo.txt`. Sirve para tener
varios ejemplos, por ejemplo `day05.sample2.txt`.

### Desde VS Code

- **Terminal integrada**: `` Ctrl+` `` abre la terminal y ahí corrés los comandos de arriba.
- **Debug**: poné un breakpoint en `DayXX.cs`, abrí *Run and Debug*, elegí *C#* y pasá los argumentos
  (por ejemplo `2 sample`) en el `launch.json` que genera:
  `"args": ["2", "sample"]`.

---

## Descarga automática del input (opcional)

1. Entrá a adventofcode.com con tu cuenta.
2. Abrí las DevTools (`Cmd+Option+I`) → *Application* → *Cookies* → `https://adventofcode.com`.
3. Copiá el valor de la cookie `session`.
4. Agregá esta línea a tu `~/.zshrc` (después abrí una terminal nueva):

   ```bash
   export AOC_SESSION=el_valor_que_copiaste
   ```

A partir de ahí, si `dayXX.txt` no existe, el programa lo descarga y lo guarda la primera vez que
corrés el día. La cookie dura alrededor de un mes. Si la descarga falla, renovála.

> Los archivos de `Inputs/` están en `.gitignore`: AoC pide no publicar los inputs personales.
