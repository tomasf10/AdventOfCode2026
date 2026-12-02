namespace AdventOfCode.Core;

/// <summary>Helpers de parseo habituales en Advent of Code.</summary>
public static class Extensions
{
    public static string[] Lines(this string input) =>
        input.Split('\n', StringSplitOptions.RemoveEmptyEntries);

    /// <summary>Bloques separados por una línea en blanco.</summary>
    public static string[] Blocks(this string input) =>
        input.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

    public static char[][] Grid(this string input) =>
        input.Lines().Select(l => l.ToCharArray()).ToArray();

    /// <summary>Extrae todos los enteros (con signo) de un texto.</summary>
    public static long[] Longs(this string text) =>
        System.Text.RegularExpressions.Regex.Matches(text, @"-?\d+")
            .Select(m => long.Parse(m.Value)).ToArray();

    public static int[] Ints(this string text) =>
        text.Longs().Select(x => (int)x).ToArray();
}

public readonly record struct Point(int X, int Y)
{
    public static readonly Point Up = new(0, -1), Down = new(0, 1), Left = new(-1, 0), Right = new(1, 0);
    public static readonly Point[] Cardinal = [Up, Right, Down, Left];
    public static readonly Point[] AllNeighbors =
        [new(-1, -1), Up, new(1, -1), Left, Right, new(-1, 1), Down, new(1, 1)];

    public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
    public static Point operator *(Point a, int k) => new(a.X * k, a.Y * k);

    public int Manhattan(Point other) => Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
    public Point TurnRight() => new(-Y, X);
    public Point TurnLeft() => new(Y, -X);
    public bool InBounds<T>(T[][] grid) => Y >= 0 && Y < grid.Length && X >= 0 && X < grid[Y].Length;
}
