using AdventOfCode.Core;
using AdventOfCode.Days;

namespace AdventOfCode.Tests.Days;

public class Day02Tests
{
    private readonly Day02 _sut = new();

    [Fact]
    public void Part1_Sample1() =>
        Assert.Equal("16", _sut.Part1(InputProvider.Normalize("obbvb")).ToString());


    [Fact]
    public void Part1_Sample2() =>
        Assert.Equal("11", _sut.Part1(InputProvider.Normalize("roygbv")).ToString());


    [Fact]
    public void Part1_Sample3() =>
        Assert.Equal("30", _sut.Part1(InputProvider.Normalize("vbgyor")).ToString());


    [Fact]
    public void Part1_Sample4() =>
        Assert.Equal("35", _sut.Part1(InputProvider.Normalize("vvvvvv")).ToString());

    // -----------------------------------------------

    [Fact]
    public void Part2_Sample1() =>
        Assert.Equal("32", _sut.Part2(InputProvider.Normalize("rybryb")).ToString());


    [Fact]
    public void Part2_Sample2() =>
        Assert.Equal("33", _sut.Part2(InputProvider.Normalize("vrvbvg")).ToString());


    [Fact]
    public void Part2_Sample3() =>
        Assert.Equal("55", _sut.Part2(InputProvider.Normalize("groovyyoyo")).ToString());


    [Fact]
    public void Part2_Sample4() =>
        Assert.Equal("103", _sut.Part2(InputProvider.Normalize("roygbvroygbvroygbv")).ToString());
}
