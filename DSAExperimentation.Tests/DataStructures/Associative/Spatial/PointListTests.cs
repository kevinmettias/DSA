using DSAExperimentation.DataStructures.Associative.Spatial;

namespace DSAExperimentation.Tests.DataStructures.Associative.Spatial;

// PointList, the list of points: each member once; the range-counting contract suite holds the laws.
public sealed partial class PointListTests
{
    [Fact]
    public void Count_IsThePointsAdded()
    {
        var counts = new PointList();
        counts.Add(0, 0);
        counts.Add(5, 5);

        Assert.Equal(2, counts.Count);
    }

    [Fact]
    public void Add_ThenCountIn_FindsThePoint()
    {
        var counts = new PointList();
        counts.Add(3, 7);

        Assert.Equal(1, counts.CountIn(3, 7, 3, 7));
    }

    [Fact]
    public void CountIn_ARectangleMissingEveryPoint_IsZero()
    {
        var counts = new PointList();
        counts.Add(3, 7);

        Assert.Equal(0, counts.CountIn(0, 0, 2, 9));
    }
}
