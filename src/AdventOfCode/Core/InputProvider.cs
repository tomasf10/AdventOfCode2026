using System.Net;

namespace AdventOfCode.Core;

/// <summary>
/// Reads the input from Inputs/dayXX.txt. If it doesn't exist and the AOC_SESSION
/// environment variable is set (adventofcode.com "session" cookie), it downloads and caches it.
/// </summary>
public static class InputProvider
{
    public const int Year = 2026;

    public static string InputsDir { get; } = FindInputsDir();

    public static string PathFor(int day, string? suffix = null) =>
        Path.Combine(InputsDir, $"day{day:00}{suffix}.txt");

    public static async Task<string> GetAsync(int day, string? suffix = null)
    {
        var path = PathFor(day, suffix);
        if (!File.Exists(path))
        {
            if (suffix is not null)
                throw new FileNotFoundException($"File not found: {path}");
            await DownloadAsync(day, path);
        }
        return Normalize(await File.ReadAllTextAsync(path));
    }

    public static string Normalize(string raw) => raw.Replace("\r\n", "\n").TrimEnd('\n');

    private static async Task DownloadAsync(int day, string path)
    {
        var session = Environment.GetEnvironmentVariable("AOC_SESSION");
        if (string.IsNullOrWhiteSpace(session))
            throw new FileNotFoundException(
                $"{path} not found. Paste the input there or set AOC_SESSION to download it automatically.");

        var handler = new HttpClientHandler { CookieContainer = new CookieContainer() };
        handler.CookieContainer.Add(new Uri("https://adventofcode.com"), new Cookie("session", session.Trim()));
        using var http = new HttpClient(handler);
        http.DefaultRequestHeaders.UserAgent.ParseAdd("aoc-dotnet-runner/1.0");

        Console.WriteLine($"Downloading input for day {day}...");
        var response = await http.GetAsync($"https://adventofcode.com/{Year}/day/{day}/input");
        response.EnsureSuccessStatusCode();
        Directory.CreateDirectory(InputsDir);
        await File.WriteAllTextAsync(path, await response.Content.ReadAsStringAsync());
    }

    /// <summary>Finds the src/AdventOfCode/Inputs folder by walking up from the execution directory.</summary>
    private static string FindInputsDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "src", "AdventOfCode", "Inputs");
            if (Directory.Exists(candidate)) return candidate;
            if (File.Exists(Path.Combine(dir.FullName, "AdventOfCode.csproj")))
                return Path.Combine(dir.FullName, "Inputs");
            dir = dir.Parent;
        }
        return Path.Combine(Directory.GetCurrentDirectory(), "Inputs");
    }
}
