using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.RangeQueries;

// The review's range-query family: one query relation over four decompositions - recursive interval
// partition, low-bit alignment, the range-update encoding and prefix totals. A consumer written
// against the contract answers the same on each.
public sealed partial class RangeQueryTests
{
    [Fact]
    public void Query_OverEveryStructure_AnswersTheSameRangeSums()
    {
        IRangeQuery<int>[] structures =
        [
            new SegmentTree<int, Addition<int>>([1, 2, 3, 4]),
            new FenwickTree<int, Addition<int>>([1, 2, 3, 4]),
            new RangeFenwickTree<int, Addition<int>>([1, 2, 3, 4]),
            new PrefixSums<int, Addition<int>>([1, 2, 3, 4]),
        ];

        foreach (var structure in structures)
        {
            Assert.Equal(4, structure.Count);
            Assert.Equal(5, structure.Query(1, 2));
            Assert.Equal(10, structure.Query(0, 3));
            Assert.Equal(4, structure.Query(3, 3));
        }
    }

    [Fact]
    public void Query_AfterUpdates_ReflectsThemOnEveryStructure()
    {
        IRangeQuery<int>[] structures =
        [
            new SegmentTree<int, Addition<int>>([1, 2, 3, 4]),
            new FenwickTree<int, Addition<int>>([1, 2, 3, 4]),
        ];

        ((SegmentTree<int, Addition<int>>)structures[0]).Update(1, 10);
        ((FenwickTree<int, Addition<int>>)structures[1]).Add(1, 8);

        Assert.Equal(13, structures[0].Query(1, 2));
        Assert.Equal(13, structures[1].Query(1, 2));
    }

    [Fact]
    public void Query_OutOfRange_ThrowsOnEveryStructure()
    {
        IRangeQuery<int>[] structures =
        [
            new SegmentTree<int, Addition<int>>([1, 2, 3]),
            new FenwickTree<int, Addition<int>>([1, 2, 3]),
            new RangeFenwickTree<int, Addition<int>>([1, 2, 3]),
            new PrefixSums<int, Addition<int>>([1, 2, 3]),
        ];

        foreach (var structure in structures)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => structure.Query(2, 1));
            Assert.Throws<ArgumentOutOfRangeException>(() => structure.Query(0, 3));
        }
    }
}
