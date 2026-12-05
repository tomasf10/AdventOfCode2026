using AdventOfCode.Core;
using AdventOfCode.Days;

namespace AdventOfCode.Tests.Days;

public class Day05Tests
{
    private readonly Day05 _sut = new();

    private const string Sample = "[9] [*9] [/2] [1->9] [oct] [bksp]";

    [Fact]
    public void Day5_Part1_Sample() =>
        Assert.Equal("4268", _sut.Part1(InputProvider.Normalize(Sample)).ToString());

    [Fact]
    public void Part2_Sample() =>
        Assert.Equal("35332647", _sut.Part2(InputProvider.Normalize(Sample)).ToString());
}
