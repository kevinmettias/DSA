using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Spatial;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Spatial;

// PointKdTree, the k-d tree: each member once; the range-counting contract suite holds the laws.
public sealed partial class PointKdTreeTests
{
    [Fact]
    public void Count_IsThePointsAdded()
    {
        var counts = new PointKdTree();
        counts.Add(0, 0);
        counts.Add(5, 5);

        Assert.Equal(2, counts.Count);
    }

    [Fact]
    public void Add_ThenCountIn_FindsThePoint()
    {
        var counts = new PointKdTree();
        counts.Add(3, 7);

        Assert.Equal(1, counts.CountIn(3, 7, 3, 7));
    }

    [Fact]
    public void CountIn_ARectangleMissingEveryPoint_IsZero()
    {
        var counts = new PointKdTree();
        counts.Add(3, 7);

        Assert.Equal(0, counts.CountIn(0, 0, 2, 9));
    }
}
