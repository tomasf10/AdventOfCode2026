using System.Diagnostics;
using AdventOfCode.Core;

// Usage:
//   dotnet run                    -> latest implemented day
//   dotnet run -- 3               -> day 3
//   dotnet run -- 3 sample        -> day 3 with Inputs/day03.sample.txt
//   dotnet run -- all             -> all days

var solutions = SolutionRegistry.All;
if (solutions.Count == 0)
{
    Console.WriteLine("No solutions implemented yet.");
    return 1;
}

var arg = args.FirstOrDefault();
var suffix = args.Length > 1 ? "." + args[1] : null;

IEnumerable<int> days = arg switch
{
    null => [solutions.Keys.Max()],
    "all" => solutions.Keys.Order(),
    _ when int.TryParse(arg, out var d) => [d],
    _ => throw new ArgumentException($"Invalid argument: {arg}")
};

foreach (var day in days)
{
    var solution = SolutionRegistry.Get(day);
    if (solution is null)
    {
        Console.WriteLine($"Day {day} is not implemented.");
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
        Console.WriteLine($"  {name}: (not implemented)");
    }
}
