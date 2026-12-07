using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Games.LightsOut;

// A press on the classic 5x5 board advances a corner and its two neighbors, an edge cell and three,
// an inner cell and four; a wrapping board gives every cell four; the king's neighborhood gives an
// inner cell eight. Cells are numbered row by row.
public sealed partial class GridPressesTests
{
    private const int Side = 5;

    [Theory]
    [InlineData(0, new[] { 0, 5, 1 })]
    [InlineData(2, new[] { 2, 7, 1, 3 })]
    [InlineData(12, new[] { 12, 7, 17, 11, 13 })]
    [InlineData(24, new[] { 24, 19, 23 })]
    public void AddLightsAdvancedBy_Classic_AdvancesTheCellAndItsEdgeNeighborsOnTheBoard(int button, int[] expected) =>
        Assert.Equal(expected, LightsOf(Classic(wraps: false), button));

    [Fact]
    public void AddLightsAdvancedBy_Wrapping_ReachesAcrossEachSide() =>
        Assert.Equal([0, 20, 5, 4, 1], LightsOf(Classic(wraps: true), 0));

    [Fact]
    public void AddLightsAdvancedBy_KingsNeighborhood_AdvancesAllEightAround()
    {
        var presses = new GridPresses(Side, Side, GridDirections.Octilinear, wraps: false);

        Assert.Equal(
            [6, 7, 8, 11, 12, 13, 16, 17, 18],
            LightsOf(presses, 12).Order());
    }

    [Fact]
    public void AddLightsAdvancedBy_KeepsWhatTheListAlreadyHolds()
    {
        var lights = new List<int> { 99 };

        Classic(wraps: false).AddLightsAdvancedBy(0, lights);

        Assert.Equal([99, 0, 5, 1], lights);
    }

    [Fact]
    public void Counts_AreEveryCell()
    {
        var presses = new GridPresses(3, 4, GridDirections.Orthogonal, wraps: false);

        Assert.Equal(12, presses.LightCount);
        Assert.Equal(12, presses.ButtonCount);
        Assert.Equal(3, presses.Rows);
        Assert.Equal(4, presses.Columns);
    }

    private static GridPresses Classic(bool wraps) => new(Side, Side, GridDirections.Orthogonal, wraps);

    private static List<int> LightsOf<TRule>(TRule rule, int button)
        where TRule : struct, IPressRule
    {
        var lights = new List<int>();
        rule.AddLightsAdvancedBy(button, lights);
        return lights;
    }
}
