using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Fenwick;

// SumRangeFenwickTree, the two difference arrays written by hand, over a short sequence: each member once; the
// range-add contract suite holds the laws.
public sealed partial class SumRangeFenwickTreeTests
{
    private const int Length = 4;

    [Fact]
    public void Count_IsTheLength() => Assert.Equal(Length, Build().Count);

    [Fact]
    public void RangeAdd_ThenQuery_SeesTheDeltaOnEveryPosition()
    {
        var ranges = Build();
        ranges.RangeAdd(1, 2, 5);

        Assert.Equal(10, ranges.Query(0, Length - 1));
    }

    [Fact]
    public void Query_OnePosition_IsItsValue()
    {
        var ranges = Build();
        ranges.RangeAdd(0, 3, 2);

        Assert.Equal(2, ranges.Query(3, 3));
    }

    [Fact]
    public void Constructor_ANegativeLength_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new SumRangeFenwickTree<long>(-1));

    private static SumRangeFenwickTree<long> Build() => new(Length);
}
