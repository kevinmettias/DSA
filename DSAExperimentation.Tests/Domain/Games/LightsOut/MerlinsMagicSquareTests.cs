using DSAExperimentation.Domain.Games.LightsOut;

namespace DSAExperimentation.Tests.Domain.Games.LightsOut;

// Merlin's patterns as the toy plays them, cells numbered row by row: a corner toggles its quadrant,
// an edge its side, the center its cross.
public sealed partial class MerlinsMagicSquareTests
{
    [Theory]
    [InlineData(0, new[] { 0, 1, 3, 4 })]
    [InlineData(2, new[] { 1, 2, 4, 5 })]
    [InlineData(6, new[] { 3, 4, 6, 7 })]
    [InlineData(8, new[] { 4, 5, 7, 8 })]
    public void AddLightsAdvancedBy_Corner_TogglesItsQuadrant(int button, int[] expected) =>
        Assert.Equal(expected, LightsOf(button));

    [Theory]
    [InlineData(1, new[] { 0, 1, 2 })]
    [InlineData(3, new[] { 0, 3, 6 })]
    [InlineData(5, new[] { 2, 5, 8 })]
    [InlineData(7, new[] { 6, 7, 8 })]
    public void AddLightsAdvancedBy_Edge_TogglesItsSide(int button, int[] expected) =>
        Assert.Equal(expected, LightsOf(button));

    [Fact]
    public void AddLightsAdvancedBy_Center_TogglesItsCross() => Assert.Equal([1, 3, 4, 5, 7], LightsOf(4));

    [Fact]
    public void Counts_AreNine()
    {
        Assert.Equal(9, default(MerlinsMagicSquare).LightCount);
        Assert.Equal(9, default(MerlinsMagicSquare).ButtonCount);
    }

    private static List<int> LightsOf(int button)
    {
        var lights = new List<int>();
        default(MerlinsMagicSquare).AddLightsAdvancedBy(button, lights);
        return lights;
    }
}
