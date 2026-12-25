using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Products.Sequences.Aggregates;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Products.Sequences.Aggregates;

// PointAssignAsPointAdd, the dedicated sum segment tree made to accumulate: each member once; the range frontier's contract suite holds the laws.
public sealed partial class PointAssignAsPointAddTests
{
    private static readonly int[] Values = [3, 1, 4, 1, 5, 9, 2, 6];

    [Fact]
    public void Count_IsTheLength() => Assert.Equal(Values.Length, Build().Count);

    [Fact]
    public void Add_ThenQuery_SeesTheDelta()
    {
        var sums = Build();
        sums.Add(4, 10);

        Assert.Equal(25, sums.Query(3, 5));
    }

    [Fact]
    public void Query_TheWholeSequence_IsItsTotal() => Assert.Equal(31, Build().Query(0, Values.Length - 1));

    private static PointAssignAsPointAdd<int, Addition<int>, SumSegmentTree<int>> Build() => new(new SumSegmentTree<int>(Values));
}
