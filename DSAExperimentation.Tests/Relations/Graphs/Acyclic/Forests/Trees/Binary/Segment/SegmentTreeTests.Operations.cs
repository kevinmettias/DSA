using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

// The segment tree's operation counts on its monoid (the review's complexity contracts): a build combines
// once per internal node, a full-range query settles at the root with no combine, a subrange query
// combines only the nodes it straddles, and a point update recombines its path to the root once per
// level. A mutant that recombines unchanged nodes fails these counts while every query still answers right.
public sealed partial class SegmentTreeTests
{
    [Fact]
    public void Constructor_FourLeaves_CombinesOncePerInternalNode()
    {
        CountingSum.Reset();

        _ = new SegmentTree<int, CountingSum>([1, 2, 3, 4]);

        Assert.Equal(3, CountingSum.Combines);
    }

    [Fact]
    public void Query_FullRange_SettlesAtTheRootWithNoCombine()
    {
        var tree = new SegmentTree<int, CountingSum>([1, 2, 3, 4]);
        CountingSum.Reset();

        Assert.Equal(10, tree.Query(0, 3));
        Assert.Equal(0, CountingSum.Combines);
    }

    [Fact]
    public void Query_HalfRange_CombinesAtOneStraddlingNode()
    {
        var tree = new SegmentTree<int, CountingSum>([1, 2, 3, 4]);
        CountingSum.Reset();

        Assert.Equal(3, tree.Query(0, 1));
        Assert.Equal(1, CountingSum.Combines);
    }

    [Fact]
    public void Update_OneLeaf_RecombinesItsPathToTheRootOnce()
    {
        var tree = new SegmentTree<int, CountingSum>([1, 2, 3, 4]);
        CountingSum.Reset();

        tree.Update(0, 10);

        Assert.Equal(2, CountingSum.Combines);
        Assert.Equal(19, tree.Query(0, 3));
    }

    private struct CountingSum : IMonoid<int>
    {
        public static int Combines { get; private set; }

        public static int Identity => 0;

        public static void Reset() => Combines = 0;

        public static int Combine(int left, int right)
        {
            Combines++;
            return left + right;
        }
    }
}
