using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// The forest's policies change cost, not answers, and the cost is a tree's height, which DepthOf reads: rank and
// size keep every tree at most floor(log2 n) tall with no compression, even under the union order that builds a
// path when linking is naive; full compression leaves a found path one link from its root.
public sealed partial class UnionFindForestTests
{
    private const int Universe = 64;

    [Fact]
    public void DepthOf_LinkingByRank_StaysWithinTheLogBound() =>
        Assert.True(TallestAfterChain(new UnionFindForest<LinkByRank, NoCompression>(Universe)) <= int.Log2(Universe));

    [Fact]
    public void DepthOf_LinkingBySize_StaysWithinTheLogBound() =>
        Assert.True(TallestAfterChain(new UnionFindForest<LinkBySize, NoCompression>(Universe)) <= int.Log2(Universe));

    [Fact]
    public void DepthOf_LinkingNaively_BuildsAPath() =>
        Assert.Equal(Universe - 1, TallestAfterChain(new UnionFindForest<LinkNaively, NoCompression>(Universe)));

    [Fact]
    public void Find_UnderFullCompression_LeavesThePathOneLinkFromTheRoot()
    {
        var forest = new UnionFindForest<LinkNaively, FullCompression>(Universe);
        BuildPath(forest);

        forest.Find(0);

        Assert.Equal(1, forest.DepthOf(0));
    }

    [Fact]
    public void Union_TwoSingletons_LeavesOneSet()
    {
        var forest = new UnionFindForest<LinkByRank, FullCompression>(Universe);

        forest.Union(3, 7);

        Assert.Equal(forest.Find(3), forest.Find(7));
    }

    [Fact]
    public void IsConnected_BeforeAnyUnion_IsFalse() => Assert.False(new UnionFindForest<LinkBySize, PathHalving>(Universe).IsConnected(0, 1));

    [Fact]
    public void Count_IsTheUniverseSize() => Assert.Equal(Universe, new UnionFindForest<LinkNaively, NoCompression>(Universe).Count);

    [Fact]
    public void UnionFindForest_ANegativeCount_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnionFindForest<LinkByRank, FullCompression>(-1));

    [Fact]
    public void DepthOf_AnElementOutsideTheUniverse_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new UnionFindForest<LinkByRank, FullCompression>(Universe).DepthOf(Universe));

    // The union order that puts each element's root under the next one's, then the tallest tree's height.
    private static int TallestAfterChain<TLinking, TCompression>(UnionFindForest<TLinking, TCompression> forest)
        where TLinking : struct, ILinkingPolicy
        where TCompression : struct, ICompressionPolicy
    {
        BuildPath(forest);

        return Enumerable.Range(0, Universe).Max(forest.DepthOf);
    }

    private static void BuildPath<TLinking, TCompression>(UnionFindForest<TLinking, TCompression> forest)
        where TLinking : struct, ILinkingPolicy
        where TCompression : struct, ICompressionPolicy
    {
        for (var element = 0; element + 1 < Universe; element++)
        {
            forest.Union(element + 1, element);
        }
    }
}
