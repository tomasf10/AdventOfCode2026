namespace AdventOfCode.Core;

/// <summary>
/// Contrato que implementa cada día. El input llega como texto crudo
/// (sin el salto de línea final) para que cada día lo parsee como quiera.
/// </summary>
public interface ISolution
{
    int Day { get; }
    string Title => $"Day {Day:00}";

    object Part1(string input);
    object Part2(string input);
}
