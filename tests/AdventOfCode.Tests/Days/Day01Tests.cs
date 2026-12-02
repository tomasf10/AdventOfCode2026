using AdventOfCode.Core;
using AdventOfCode.Days;

namespace AdventOfCode.Tests.Days;

public class Day01Tests
{
    private readonly Day01 _sut = new();

    private const string Sample = """
        57
        57
        55
        57
        76
        78
        57
        45
        43
        78
        43
        76
        43
        78
        57
        45
        57
        76
        43
        43
        76
        """;

    [Fact]
    public void Part1_Sample() =>
        Assert.Equal("186276", _sut.Part1(InputProvider.Normalize(Sample)).ToString());

    [Fact]
    public void Part2_Sample() =>
        Assert.Equal("193050", _sut.Part2(InputProvider.Normalize(Sample)).ToString());
}
