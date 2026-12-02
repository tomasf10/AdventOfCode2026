using System.Diagnostics;
using AdventOfCode.Core;

// Uso:
//   dotnet run                    -> último día implementado
//   dotnet run -- 3               -> día 3
//   dotnet run -- 3 sample        -> día 3 con Inputs/day03.sample.txt
//   dotnet run -- all             -> todos los días

var solutions = SolutionRegistry.All;
if (solutions.Count == 0)
{
    Console.WriteLine("No hay soluciones implementadas todavía.");
    return 1;
}

var arg = args.FirstOrDefault();
var suffix = args.Length > 1 ? "." + args[1] : null;

IEnumerable<int> days = arg switch
{
    null => [solutions.Keys.Max()],
    "all" => solutions.Keys.Order(),
    _ when int.TryParse(arg, out var d) => [d],
    _ => throw new ArgumentException($"Argumento inválido: {arg}")
};

foreach (var day in days)
{
    var solution = SolutionRegistry.Get(day);
    if (solution is null)
    {
        Console.WriteLine($"El día {day} no está implementado.");
        continue;
    }

    string input;
    try { input = await InputProvider.GetAsync(day, suffix); }
    catch (Exception ex) when (ex is FileNotFoundException or HttpRequestException)
    {
        Console.WriteLine($"[{solution.Title}] {ex.Message}");
        continue;
    }

    Console.WriteLine($"== {solution.Title} {(suffix is null ? "" : $"({suffix.TrimStart('.')})")}");
    Run("Part 1", () => solution.Part1(input));
    Run("Part 2", () => solution.Part2(input));
    Console.WriteLine();
}
return 0;

static void Run(string name, Func<object> part)
{
    var sw = Stopwatch.StartNew();
    try
    {
        var result = part();
        sw.Stop();
        Console.WriteLine($"  {name}: {result,-20} ({sw.Elapsed.TotalMilliseconds:F2} ms)");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine($"  {name}: (sin implementar)");
    }
}
