using AdventOfCode.Core;

namespace AdventOfCode.Tests;

public class RegistryTests
{
    [Fact]
    public void Days_are_unique_and_in_range() =>
        Assert.All(SolutionRegistry.All.Keys, d => Assert.InRange(d, 1, 25));

    [Fact]
    public void Helpers_parse_numbers() =>
        Assert.Equal([3L, -4L, 12L], "a=3, b=-4 -> 12".Longs());
}
