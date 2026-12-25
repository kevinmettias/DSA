using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;

namespace DSAExperimentation.Tests.Products.Sequences.Aggregates;

// DifferenceTrees over two dedicated sum Fenwick trees and a short sequence: each member once; the range-add contract
// suite holds the laws under both point-add structures.
public sealed partial class DifferenceTreesTests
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
    public void Constructor_ANegativeLength_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DifferenceTrees<long, SumFenwickTree<long>>(-1, count => new(count)));

    private static DifferenceTrees<long, SumFenwickTree<long>> Build() => new(Length, count => new(count));
}
