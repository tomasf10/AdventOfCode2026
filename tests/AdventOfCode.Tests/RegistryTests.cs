using AdventOfCode.Core;

namespace AdventOfCode.Tests;

public class RegistryTests
{
    [Fact]
    public void Days_are_unique_and_in_range() =>
        Assert.All(SolutionRegistry.All.Keys, d => Assert.InRange(d, 1, 25));
}
