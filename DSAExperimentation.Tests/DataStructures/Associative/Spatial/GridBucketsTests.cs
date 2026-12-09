using DSAExperimentation.DataStructures.Associative.Spatial;

namespace DSAExperimentation.Tests.DataStructures.Associative.Spatial;

// GridBuckets, the grid buckets in cells of side two: each member once; the range-counting contract suite holds the laws.
public sealed partial class GridBucketsTests
{
    [Fact]
    public void Count_IsThePointsAdded()
    {
        var counts = new GridBuckets(2);
        counts.Add(0, 0);
        counts.Add(5, 5);

        Assert.Equal(2, counts.Count);
    }

    [Fact]
    public void Add_ThenCountIn_FindsThePoint()
    {
        var counts = new GridBuckets(2);
        counts.Add(3, 7);

        Assert.Equal(1, counts.CountIn(3, 7, 3, 7));
    }

    // With cells of side two, -1 belongs to the cell [-2, -1], not to [0, 1]: a rectangle covering [0, 1] whole must
    // not count the neighbour.
    [Fact]
    public void CountIn_ANegativeNeighbour_StaysInItsOwnCell()
    {
        var counts = new GridBuckets(2);
        counts.Add(-1, 0);
        counts.Add(0, 0);

        Assert.Equal(1, counts.CountIn(0, 0, 1, 1));
    }

    [Fact]
    public void CountIn_ARectangleMissingEveryPoint_IsZero()
    {
        var counts = new GridBuckets(2);
        counts.Add(3, 7);

        Assert.Equal(0, counts.CountIn(0, 0, 2, 9));
    }
}
