using AdventOfCode.Core;
using AdventOfCode.Days;

namespace AdventOfCode.Tests.Days;

public class Day01Tests
{
    private readonly Day01 _sut = new();

    private const string Sample = """
        TODO
        """;

    [Fact(Skip = "Completar con el ejemplo del enunciado")]
    public void Part1_Sample() =>
        Assert.Equal("0", _sut.Part1(InputProvider.Normalize(Sample)).ToString());

    [Fact(Skip = "Completar con el ejemplo del enunciado")]
    public void Part2_Sample() =>
        Assert.Equal("0", _sut.Part2(InputProvider.Normalize(Sample)).ToString());
}
