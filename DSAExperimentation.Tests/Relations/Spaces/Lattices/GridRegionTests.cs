using DSAExperimentation.Relations.Graphs.Grids.Surfaces;
using DSAExperimentation.Relations.Spaces.Lattices;

namespace DSAExperimentation.Tests.Relations.Spaces.Lattices;

// Steps inside a rectangle land where row-by-row numbering says; off a bounded one they land nowhere,
// and on a torus they come back on the opposite side, both ways and past several widths.
public sealed partial class GridRegionTests
{
    private static readonly GridRegion Bounded = new(3, 4, wraps: false);
    private static readonly GridRegion Torus = new(3, 4, wraps: true);

    [Fact]
    public void Counts_AreRowsColumnsAndTheirProduct()
    {
        Assert.Equal((3, 4, 12, false), (Bounded.Rows, Bounded.Columns, Bounded.CellCount, Bounded.Wraps));
        Assert.True(Torus.Wraps);
    }

    [Theory]
    [InlineData(5, 1, 0, 9)]
    [InlineData(5, -1, 1, 2)]
    [InlineData(0, 0, 3, 3)]
    public void TryStep_Inside_LandsRowByRow(int cell, int deltaRow, int deltaCol, int expected)
    {
        Assert.True(Bounded.TryStep(cell, new GridStep(deltaRow, deltaCol), out var reached));
        Assert.Equal(expected, reached);
    }

    [Theory]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, -1)]
    [InlineData(11, 1, 0)]
    [InlineData(3, 0, 1)]
    public void TryStep_OffABoundedRectangle_LandsNowhere(int cell, int deltaRow, int deltaCol)
    {
        Assert.False(Bounded.TryStep(cell, new GridStep(deltaRow, deltaCol), out var reached));
        Assert.Equal(-1, reached);
    }

    [Theory]
    [InlineData(0, -1, 0, 8)]
    [InlineData(0, 0, -1, 3)]
    [InlineData(11, 1, 1, 0)]
    [InlineData(5, 7, -9, 8)]
    public void TryStep_OnATorus_WrapsToTheOppositeSide(int cell, int deltaRow, int deltaCol, int expected)
    {
        Assert.True(Torus.TryStep(cell, new GridStep(deltaRow, deltaCol), out var reached));
        Assert.Equal(expected, reached);
    }

    [Fact]
    public void AddNeighbors_KeepsTheNeighborhoodsOrderAndWhatTheListHeld()
    {
        var cells = new List<int> { 99 };

        Bounded.AddNeighbors(0, GridDirections.Orthogonal, cells);

        Assert.Equal([99, 4, 1], cells);
    }

    [Fact]
    public void AddNeighbors_NarrowTorus_CountsEachStepOnce()
    {
        // On one row, up and down both return to the cell itself.
        var cells = new List<int>();

        new GridRegion(1, 3, wraps: true).AddNeighbors(1, GridDirections.Orthogonal, cells);

        Assert.Equal([1, 1, 0, 2], cells);
    }
}
