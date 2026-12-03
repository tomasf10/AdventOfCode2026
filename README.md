# Advent of Code 2026 — C# / .NET 10

All commands are run from the project root (the `AdventOfCode2026` folder).

## Structure

```
src/AdventOfCode/
  Core/ISolution.cs        contract for each day (Part1 / Part2)
  Core/InputProvider.cs    reads Inputs/dayXX.txt or downloads it with AOC_SESSION
  Core/Extensions.cs       helpers: Lines(), Blocks(), Grid(), Ints(), Longs(), Point
  Days/DayXX.cs            ← YOUR SOLUTIONS GO HERE
  Inputs/                  ← INPUTS GO HERE (ignored by git)
tests/AdventOfCode.Tests/
  Days/DayXXTests.cs       tests with the puzzle example
```

---

## Step by step to solve a day

The example uses day 2. For day 1 skip step 1, because `Day01.cs` already exists.

### 1. Create the day's files

```bash
./new-day.sh 2
```

It creates three files:

| File | What it's for |
|---|---|
| `src/AdventOfCode/Days/Day02.cs` | your solution |
| `tests/AdventOfCode.Tests/Days/Day02Tests.cs` | test with the example |
| `src/AdventOfCode/Inputs/day02.sample.txt` | the puzzle example |

### 2. Add the input

There are two different inputs:

**a) The puzzle example**: the small block of text that appears on the puzzle page.
Copy it and paste it as-is into:

```
src/AdventOfCode/Inputs/day02.sample.txt
```

**b) Your real input**: open `https://adventofcode.com/2026/day/2/input`, copy everything
(`Cmd+A`, `Cmd+C`) and paste it into a new file:

```
src/AdventOfCode/Inputs/day02.txt
```

> The name uses two digits: `day02.txt`, not `day2.txt`.

You can also have the real input downloaded automatically (see [Automatic download](#automatic-input-download-optional)).

### 3. Write the solution

Open `src/AdventOfCode/Days/Day02.cs`:

```csharp
public class Day02 : ISolution
{
    public int Day => 2;

    public object Part1(string input)
    {
        var lines = input.Lines();          // input = contents of the .txt, without the trailing newline
        throw new NotImplementedException();
    }

    public object Part2(string input)
    {
        throw new NotImplementedException();
    }
}
```

- `input` holds the whole file as a `string`.
- Return the result with `return`, whether it's an `int`, `long` or `string`.
- While a part still has `throw new NotImplementedException()`, the program shows it as "(not implemented)".

Available helpers (in `Core/Extensions.cs`):

```csharp
input.Lines()     // string[] with one line per element
input.Blocks()    // string[] of blocks separated by a blank line
input.Grid()      // char[][] for maps or grids
"a=3, b=-4".Ints()  // int[] { 3, -4 } (Longs() also exists)
new Point(x, y)   // with +, -, Manhattan, TurnLeft/Right, Point.Cardinal, InBounds(grid)
```

### 4. Try it with the example

```bash
dotnet run --project src/AdventOfCode -- 2 sample
```

It uses `day02.sample.txt`. Compare the output with the example answer in the puzzle.

### 5. Run it with your real input

```bash
dotnet run --project src/AdventOfCode -- 2
```

Output:

```
== Day 02
  Part 1: 12345                (1.23 ms)
  Part 2: (not implemented)
```

Copy the number into the AoC page and submit it. Part 2 then appears: implement `Part2`
in the same file and repeat steps 4 and 5.

> **Part 2 uses the same input as part 1**, so there's nothing to add: `day02.txt`
> works for both. If part 2 comes with a different example, save it as
> `day02.sample2.txt` and run it with `dotnet run --project src/AdventOfCode -- 2 sample2`.

> If the solution is slow, run it in Release mode:
> `dotnet run -c Release --project src/AdventOfCode -- 2`

### 6. (Optional) Add a test

In `tests/AdventOfCode.Tests/Days/Day02Tests.cs`:

1. Replace `TODO` with the puzzle example.
2. Change `"0"` to the expected answer.
3. Remove the `(Skip = "...")` from the `[Fact]`.

```bash
dotnet test
```

That way, if you refactor later, you know you didn't break anything.

---

## Useful commands

```bash
dotnet run --project src/AdventOfCode               # latest implemented day
dotnet run --project src/AdventOfCode -- 5          # day 5 with real input
dotnet run --project src/AdventOfCode -- 5 sample   # day 5 with day05.sample.txt
dotnet run --project src/AdventOfCode -- all        # all days
dotnet test                                         # all tests
```

The second argument picks the file: `-- 5 foo` reads `Inputs/day05.foo.txt`. Useful for keeping
several examples, e.g. `day05.sample2.txt`.

### From VS Code

- **Integrated terminal**: `` Ctrl+` `` opens the terminal, where you run the commands above.
- **Debug**: set a breakpoint in `DayXX.cs`, open *Run and Debug*, choose *C#* and pass the arguments
  (e.g. `2 sample`) in the generated `launch.json`:
  `"args": ["2", "sample"]`.

---

## Automatic input download (optional)

1. Log in to adventofcode.com with your account.
2. Open DevTools (`Cmd+Option+I`) → *Application* → *Cookies* → `https://adventofcode.com`.
3. Copy the value of the `session` cookie.
4. Add this line to your `~/.zshrc` (then open a new terminal):

   ```bash
   export AOC_SESSION=the_value_you_copied
   ```

From then on, if `dayXX.txt` doesn't exist, the program downloads and saves it the first time
you run that day. The cookie lasts about a month. If the download fails, renew it.

> The files in `Inputs/` are in `.gitignore`: AoC asks that personal inputs not be published.
