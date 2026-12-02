using System.Net;

namespace AdventOfCode.Core;

/// <summary>
/// Lee el input de Inputs/dayXX.txt. Si no existe y está definida la variable
/// de entorno AOC_SESSION (cookie "session" de adventofcode.com), lo descarga y lo cachea.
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
                throw new FileNotFoundException($"No existe el archivo {path}");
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
                $"No se encontró {path}. Pegá el input ahí o definí AOC_SESSION para descargarlo automáticamente.");

        var handler = new HttpClientHandler { CookieContainer = new CookieContainer() };
        handler.CookieContainer.Add(new Uri("https://adventofcode.com"), new Cookie("session", session.Trim()));
        using var http = new HttpClient(handler);
        http.DefaultRequestHeaders.UserAgent.ParseAdd("aoc-dotnet-runner/1.0");

        Console.WriteLine($"Descargando input del día {day}...");
        var response = await http.GetAsync($"https://adventofcode.com/{Year}/day/{day}/input");
        response.EnsureSuccessStatusCode();
        Directory.CreateDirectory(InputsDir);
        await File.WriteAllTextAsync(path, await response.Content.ReadAsStringAsync());
    }

    /// <summary>Busca la carpeta src/AdventOfCode/Inputs subiendo desde el directorio de ejecución.</summary>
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
