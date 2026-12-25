using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.DisjointSets;

// The one-array forest's cost is the forest's: size keeps every tree at most floor(log2 n) tall under the union order
// that builds a path when linking is naive, the larger set's root survives a union (equal sizes keep the first's),
// and full compression leaves a found element one link from its root - two sets of two joined hang the second pair's
// child two links down. The contract suite holds the answers.
public sealed partial class SignedSizeForestTests
{
    private const int Universe = 64;

    [Fact]
    public void DepthOf_UnderTheChain_StaysWithinTheLogBound()
    {
        var forest = new SignedSizeForest(Universe);

        for (var element = 0; element + 1 < Universe; element++)
        {
            forest.Union(element + 1, element);
        }

        Assert.True(Enumerable.Range(0, Universe).Max(forest.DepthOf) <= int.Log2(Universe));
    }

    [Fact]
    public void Union_ALargerSecondSet_KeepsItsRoot()
    {
        var forest = new SignedSizeForest(Universe);
        forest.Union(1, 2);

        forest.Union(0, 2);

        Assert.Equal(1, forest.Find(0));
    }

    [Fact]
    public void Find_AnElementTwoLinksDown_LeavesItOneLinkFromTheRoot()
    {
        var forest = new SignedSizeForest(Universe);
        forest.Union(0, 1);
        forest.Union(2, 3);
        forest.Union(0, 2);

        forest.Find(3);

        Assert.Equal(1, forest.DepthOf(3));
    }

    [Fact]
    public void IsConnected_BeforeAnyUnion_IsFalse() => Assert.False(new SignedSizeForest(Universe).IsConnected(0, 1));

    [Fact]
    public void Count_IsTheUniverseSize() => Assert.Equal(Universe, new SignedSizeForest(Universe).Count);

    [Fact]
    public void SignedSizeForest_ANegativeCount_IsRefused() => Assert.Throws<ArgumentOutOfRangeException>(() => new SignedSizeForest(-1));

    [Fact]
    public void DepthOf_AnElementOutsideTheUniverse_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SignedSizeForest(Universe).DepthOf(Universe));
}
