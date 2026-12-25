using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The treap's balance as a policy (program S, R6), member by member on hand-shaped trees: a fresh word is the stream's
// next draw, a refresh keeps the priority, a repair rotates a child with a smaller priority above its parent, and
// removal merges the children with the smaller priority on top. Without a stream the policy refuses to draw.
public sealed partial class PriorityBalanceTests
{
    private const int StreamSeed = 7;

    private static readonly SearchTreeRotator<int, int, PriorityBalance, SubtreeSize<int>> Rotator =
        new(new PriorityBalance(new Random(StreamSeed)));

    private static readonly NodeBuilder<PriorityBalance> Tree = new(Rotator);

    [Fact]
    public void PriorityBalance_RefusesANullStream()
    {
        Random? none = null;

        Assert.Throws<ArgumentNullException>(() => new PriorityBalance(none!));
    }

    [Fact]
    public void Fresh_DrawsTheStreamsNextValue() =>
        Assert.Equal(new Random(StreamSeed).Next(), new PriorityBalance(new Random(StreamSeed)).Fresh());

    [Fact]
    public void Fresh_OnTheDefaultPolicy_Refuses() =>
        Assert.Throws<InvalidOperationException>(() => default(PriorityBalance).Fresh());

    [Fact]
    public void RefreshWord_KeepsThePriority()
    {
        var node = Tree.Leaf(1, word: 42);

        default(PriorityBalance).RefreshWord(node);

        Assert.Equal(42, node.Balance);
    }

    [Fact]
    public void Repair_AChildWithASmallerPriority_RotatesItUp()
    {
        var left = Tree.Join(Tree.Leaf(1, word: 30), 2, null, word: 5);
        var right = Tree.Join(null, 4, Tree.Leaf(5, word: 30), word: 5);

        var fromLeft = default(PriorityBalance).Repair(Tree.Join(left, 3, null, word: 10), Rotator);
        var fromRight = default(PriorityBalance).Repair(Tree.Join(null, 3, right, word: 10), Rotator);

        Assert.Equal([1, 2, 3], ComposedTreeFixtures.InOrder(fromLeft));
        Assert.Equal([3, 4, 5], ComposedTreeFixtures.InOrder(fromRight));
        Assert.Equal((2, 3, 4, 3), (fromLeft.Value, fromLeft.Summary, fromRight.Value, fromRight.Summary));
    }

    [Fact]
    public void Repair_AHeapOrderedNode_LeavesIt()
    {
        var node = Tree.Join(Tree.Leaf(1, word: 20), 2, null, word: 10);

        Assert.Same(node, default(PriorityBalance).Repair(node, Rotator));
    }

    [Fact]
    public void Remove_MergesTheChildrenWithTheSmallerPriorityOnTop()
    {
        var root = default(PriorityBalance).Remove(Tree.Join(Tree.Leaf(2, word: 10), 5, Tree.Leaf(8, word: 3), word: 1), Rotator);

        Assert.NotNull(root);
        Assert.Equal([2, 8], ComposedTreeFixtures.InOrder(root));
        Assert.Equal((8, 3, 2), (root.Value, root.Balance, root.Summary));
    }
}
