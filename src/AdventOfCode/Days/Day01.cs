using AdventOfCode.Core;

namespace AdventOfCode.Days;

public class Day01 : ISolution
{
    public int Day => 1;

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
