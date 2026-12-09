using DSAExperimentation.DataStructures.Associative.Spatial;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.DataStructures.Associative.Spatial;

// GridCounts over the two-dimensional Fenwick tree: each member once, and a point outside the grid refused; the
// range-counting contract suite holds the laws under three point-add rectangle queries.
public sealed partial class GridCountsTests
{
    private const int Side = 10;

    [Fact]
    public void Count_IsThePointsAdded()
    {
        var counts = Build();
        counts.Add(0, 0);
        counts.Add(0, 0);

        Assert.Equal(2, counts.Count);
    }

    [Fact]
    public void Add_ThenCountIn_FindsThePoint()
    {
        var counts = Build();
        counts.Add(3, 7);

        Assert.Equal(1, counts.CountIn(3, 7, 3, 7));
    }

    [Fact]
    public void Add_APointOutsideTheGrid_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => Build().Add(Side, 0));

    [Fact]
    public void CountIn_ARectangleWhollyOutside_IsZero() => Assert.Equal(0, Build().CountIn(Side, Side, Side * 2, Side * 2));

    private static GridCounts<MatrixFenwickTree<int, Addition<int>>> Build() => new(Side, Side, rows => new(rows));
}
