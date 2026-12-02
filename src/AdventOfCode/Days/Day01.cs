using AdventOfCode.Core;

namespace AdventOfCode.Days;

public class Day01 : ISolution
{
    public int Day => 1;

    /// <summary>
    /// Part 1: the input is a list of numbers, one per line. Find the 3 values that
    /// appear most often and return the product of those 3 values.
    /// </summary>
    public object Part1(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var dict = new Dictionary<string, int>();

        foreach(var line in lines)
        {
            if (dict.ContainsKey(line)) {
                dict[line]++;
            } else
            {
                dict.Add(line, 1);
            }
        }

        var orderedDict = dict.OrderByDescending(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        var top3 = orderedDict.Take(3).ToList();

        Console.WriteLine($"Top 3: {string.Join(", ", top3.Select(x => $"{x.Key} ({x.Value})"))}");

        return top3.Select(x => int.Parse(x.Key)).Aggregate((a, b) => a * b);
    }

    /// <summary>
    /// Part 2: same list, but take the 3 values that appear least often and return
    /// the product of those 3 values.
    /// </summary>
    public object Part2(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        var dict = new Dictionary<string, int>();

        foreach(var line in lines)
        {
            if (dict.ContainsKey(line)) {
                dict[line]++;
            } else
            {
                dict.Add(line, 1);
            }
        }

        var orderedDict = dict.OrderBy(x => x.Value).ToDictionary(x => x.Key, x => x.Value);

        var top3 = orderedDict.Take(3).ToList();

        Console.WriteLine($"Least Top 3: {string.Join(", ", top3.Select(x => $"{x.Key} ({x.Value})"))}");

        return top3.Select(x => int.Parse(x.Key)).Aggregate((a, b) => a * b);
    }
}
