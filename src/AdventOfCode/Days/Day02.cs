using AdventOfCode.Core;

namespace AdventOfCode.Days;

public class Day02 : ISolution
{
    public int Day => 2;

    private char[] Pattern => new char[] {'r', 'o', 'y', 'g', 'b', 'v', 'r', 'o', 'y', 'g', 'b', 'v'};

    /// <summary>
    /// Part 1: a robot moves forward along a circular track of colored tiles that repeats
    /// red, orange, yellow, green, blue, violet (r o y g b v). It starts on red and the
    /// input is a string of waypoint colors to visit in order. For each waypoint the robot
    /// moves forward to the next tile of that color (always at least one step, so repeating
    /// the current color costs a full lap of 6). Return the total distance traveled.
    /// Example: "obbvb" -> 1 + 3 + 6 + 1 + 5 = 16.
    /// </summary>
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

    /// <summary>
    /// Part 2: same track and starting point, but the waypoints are regrouped by color and
    /// visited in the order red, violet, blue, green, yellow, orange (all waypoints of a
    /// color in a row). The robot still only moves forward, so each extra waypoint of the
    /// same color costs a full lap of 6. Return the total distance traveled.
    /// Example: "rybryb" -> r: 6 + 6, b: 4 + 6, y: 4 + 6 = 32.
    /// </summary>
    public object Part2(string input)
    {
        var waypoints = input.ToCharArray();

        // Count waypoints
        // 'r', 'o', 'y', 'g', 'b', 'v'
        var dict = new Dictionary<char, int>()
        {
            { 'r', 0 }, { 'v', 0 }, { 'b', 0 }, { 'g', 0 }, { 'y', 0 }, { 'o', 0 },
        };

        foreach(var waypoint in waypoints)
        {
            dict[waypoint]++;
        }

        Console.WriteLine($"dict: {string.Join(", ", dict.Select(x => $"{x.Key} ({x.Value})"))}");

        // Calculate distance from furdest waypoint to nearest
        var totalDistance = 0;
        var initialWaypoint = 'r';
        foreach(var kvp in dict)
        {
            if (kvp.Value > 0)
            {
                // Calculate distance between two different waypoints
                var first = Array.IndexOf(Pattern, initialWaypoint);
                var second = Array.IndexOf(Pattern, kvp.Key, first + 1);
                var dist = second - first;

                totalDistance += dist;

                // Add distance for between two same waypoints
                totalDistance += (kvp.Value - 1) * 6;

                // Update initialWaypoint for the next round
                initialWaypoint = kvp.Key;
            }
        }
        Console.WriteLine($"totalDistance: {totalDistance}");

        return totalDistance;
    }
}