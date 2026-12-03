using AdventOfCode.Core;
using AdventOfCode.Days;

namespace AdventOfCode.Tests.Days;

public class Day03Tests
{
    private readonly Day03 _sut = new();

    private const string Sample1_With_1 = """
        #...#
        .....
        .....
        .....
        #...#
        """;

    private const string Sample2_With_1 = """
        .#..#
        .....
        .....
        .#..#
        .....
        """;

    private const string Sample1_With_2 = """
        #..#
        .##.
        .##.
        #..#
        """;

    private const string Sample2_With_2 = """
        #...#..
        .......
        ..#...#
        .......
        #...#..
        .......
        ..#...#
        """;

    private const string Sample_With_5 = """
        #.#.#
        .....
        #.#.#
        .....
        #.#.#
        """;

    private const string Sample_With_30 = """
        #####
        #####
        #####
        #####
        #####
        """;

    [Fact]
    public void Part1_Sample1_With_1() =>
        Assert.Equal("1", _sut.Part1(InputProvider.Normalize(Sample1_With_1)).ToString());

    [Fact]
    public void Part1_Sample2_With_1() =>
        Assert.Equal("1", _sut.Part1(InputProvider.Normalize(Sample2_With_1)).ToString());

    [Fact]
    public void Part1_Sample1_With_2() =>
        Assert.Equal("2", _sut.Part1(InputProvider.Normalize(Sample1_With_2)).ToString());

    [Fact]
    public void Part1_Sample2_With_2() =>
        Assert.Equal("2", _sut.Part1(InputProvider.Normalize(Sample2_With_2)).ToString());

    [Fact]
    public void Part1_Sample_With_5() =>
        Assert.Equal("5", _sut.Part1(InputProvider.Normalize(Sample_With_5)).ToString());

    [Fact]
    public void Part1_Sample_With_30() =>
        Assert.Equal("30", _sut.Part1(InputProvider.Normalize(Sample_With_30)).ToString());

    // [Fact]
    // public void Part2_Sample() =>
    //     Assert.Equal("193050", _sut.Part2(InputProvider.Normalize(Sample)).ToString());
}
