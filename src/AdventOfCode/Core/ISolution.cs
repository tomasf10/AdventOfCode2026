namespace AdventOfCode.Core;

/// <summary>
/// Contract implemented by each day. The input arrives as raw text
/// (without the trailing newline) so each day can parse it however it wants.
/// </summary>
public interface ISolution
{
    int Day { get; }
    string Title => $"Day {Day:00}";

    object Part1(string input);
    object Part2(string input);
}
