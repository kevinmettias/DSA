using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The unbalanced tree as a policy (program S, R6): no word, a repair that changes nothing even on a chain, and
// removal by the successor - a leaf leaves nothing, a node with one child gives way to it.
public sealed partial class NoBalanceTests
{
    private static readonly SearchTreeRotator<int, int, NoBalance, SubtreeSize<int>> Rotator = new(default);
    private static readonly NodeBuilder<NoBalance> Tree = new(Rotator);

    [Fact]
    public void Fresh_IsZero() => Assert.Equal(0, default(NoBalance).Fresh());

    [Fact]
    public void RefreshWord_LeavesTheWord()
    {
        var node = Tree.Leaf(1, word: 9);

        default(NoBalance).RefreshWord(node);

        Assert.Equal(9, node.Balance);
    }

    [Fact]
    public void Repair_AChain_LeavesIt()
    {
        var chain = Tree.Join(Tree.Join(Tree.Leaf(1), 2, null), 3, null);

        Assert.Same(chain, default(NoBalance).Repair(chain, Rotator));
    }

    [Fact]
    public void Remove_ALeaf_LeavesNothing() => Assert.Null(default(NoBalance).Remove(Tree.Leaf(1), Rotator));

    [Fact]
    public void Remove_ANodeWithOneChild_GivesWayToIt()
    {
        var child = Tree.Leaf(2);

        Assert.Same(child, default(NoBalance).Remove(Tree.Join(null, 1, child), Rotator));
    }
}
