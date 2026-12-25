using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The engine's rotator (program S, R6): each rotation keeps the in-order sequence and leaves both rewired nodes with
// an exact height and size - which needs the demoted node refreshed before the promoted one - and a refresh recomputes
// a node's word and summary from its children, an absent child summarized by the identity.
public sealed partial class SearchTreeRotatorTests
{
    private static readonly SearchTreeRotator<int, int, HeightBalance, SubtreeSize<int>> Rotator = new(default);
    private static readonly NodeBuilder<HeightBalance> Tree = new(Rotator);

    [Fact]
    public void RotateLeft_RefreshesTheDemotedNodeBeforeThePromotedOne()
    {
        var demoted = Tree.Join(null, 1, Tree.Join(null, 2, Tree.Leaf(3)));

        var root = Rotator.RotateLeft(demoted);

        Assert.Equal([1, 2, 3], ComposedTreeFixtures.InOrder(root));
        Assert.Equal((2, 2, 3, 1, 1), (root.Value, root.Balance, root.Summary, demoted.Balance, demoted.Summary));
    }

    [Fact]
    public void RotateRight_RefreshesTheDemotedNodeBeforeThePromotedOne()
    {
        var demoted = Tree.Join(Tree.Join(Tree.Leaf(1), 2, null), 3, null);

        var root = Rotator.RotateRight(demoted);

        Assert.Equal([1, 2, 3], ComposedTreeFixtures.InOrder(root));
        Assert.Equal((2, 2, 3, 1, 1), (root.Value, root.Balance, root.Summary, demoted.Balance, demoted.Summary));
    }

    [Fact]
    public void Refresh_RecomputesTheWordAndTheSummaryFromTheChildren()
    {
        var node = Tree.Join(Tree.Leaf(1), 2, null);
        node.Right = Tree.Join(null, 3, Tree.Leaf(4));

        Rotator.Refresh(node);

        Assert.Equal((3, 4), (node.Balance, node.Summary));
    }

    [Fact]
    public void SummaryOf_AnAbsentChild_IsTheIdentity() =>
        Assert.Equal(SubtreeSize<int>.Identity, SearchTreeRotator<int, int, HeightBalance, SubtreeSize<int>>.SummaryOf(null));
}
