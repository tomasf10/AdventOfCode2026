using AdventOfCode.Core;

namespace AdventOfCode.Days;

public class Day02 : ISolution
{
    public int Day => 2;

    private char[] Pattern => new char[] {'r', 'o', 'y', 'g', 'b', 'v', 'r', 'o', 'y', 'g', 'b', 'v'};

    public object Part1(string input)
    {
        var waypoints = input.ToCharArray();

        var totalDistance = 0;
        var startPoint = 0;
        foreach(var waypoint in waypoints)
        {
            var distance = 1;
            for(int i = startPoint + 1; i < Pattern.Length; i++)
            {
                if (waypoint == Pattern[i]) 
                {
                    startPoint = Array.IndexOf(Pattern, waypoint);
                    break;
                } 
                else
                {
                    distance++;
                }
            }
            
            Console.WriteLine($"robot travels distance {distance} to next blue waypoint");
            totalDistance += distance;
        }

        return totalDistance;
    }

    public object Part2(string input)
    {
        var waypoints = input.ToCharArray();


        // 'r', 'o', 'y', 'g', 'b', 'v'
        var dict = new Dictionary<char, int>()
        {
            { 'r', 0 },
            { 'v', 0 },
            { 'b', 0 },
            { 'g', 0 },
            { 'y', 0 },
            { 'o', 0 },
        };

        foreach(var waypoint in waypoints)
        {
            dict[waypoint]++;
        }

        Console.WriteLine($"dict: {string.Join(", ", dict.Select(x => $"{x.Key} ({x.Value})"))}");


        // 'r', 'o', 'y', 'g', 'b', 'v', 'r', 'o', 'y', 'g', 'b', 'v'
        var totalDistance = 0;
        var inital = 'r';
        foreach(var kvp in dict)
        {
            if (kvp.Value > 0)
            {
                var first = Array.IndexOf(Pattern, inital);
                var second = Array.IndexOf(Pattern, kvp.Key, first + 1);
                var dist = second - first;
                Console.WriteLine($"first: {first} | second: {second} | dist: {dist}");

                totalDistance += dist;
                inital = kvp.Key;

                Console.WriteLine($"1) totalDistance: {totalDistance}");

                totalDistance += (kvp.Value - 1) * 6;

                Console.WriteLine($"2) totalDistance: {totalDistance}");
            }
        }
        Console.WriteLine($"3) totalDistance: {totalDistance}");

        return totalDistance;
    }
}

/*

6           6
12          6
16          4
22          6
26          4
32          6


*/