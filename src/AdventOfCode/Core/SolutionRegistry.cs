using System.Reflection;

namespace AdventOfCode.Core;

/// <summary>Descubre por reflexión todas las clases que implementan ISolution.</summary>
public static class SolutionRegistry
{
    private static readonly Lazy<IReadOnlyDictionary<int, ISolution>> _all = new(() =>
        Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ISolution).IsAssignableFrom(t))
            .Select(t => (ISolution)Activator.CreateInstance(t)!)
            .ToDictionary(s => s.Day));

    public static IReadOnlyDictionary<int, ISolution> All => _all.Value;

    public static ISolution? Get(int day) => All.GetValueOrDefault(day);
}
