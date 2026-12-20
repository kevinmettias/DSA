using DSAExperimentation.DataStructures.Graphs.Automata;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Automata;

// The general labeled transition tree: dense state indices grown through the shared store contract, one state per
// fresh transition, the root at zero, and an unknown state refused by both operations.
public sealed partial class LabeledTransitionTreeTests
{
    [Fact]
    public void GetOrAddTargetFrom_SharesAnExistingTransitionAndAddsAFreshStateOtherwise()
    {
        var tree = new LabeledTransitionTree<char>();
        var first = tree.GetOrAddTargetFrom(LabeledTransitionTree<char>.Root, 'a');
        var again = tree.GetOrAddTargetFrom(LabeledTransitionTree<char>.Root, 'a');
        var second = tree.GetOrAddTargetFrom(LabeledTransitionTree<char>.Root, 'b');

        Assert.Equal(first, again);
        Assert.NotEqual(first, second);
        Assert.Equal(3, tree.StateCount);
    }

    [Fact]
    public void TryTargetFrom_FollowsAPathAndStopsAtAMissingLabel()
    {
        var tree = new LabeledTransitionTree<char>();
        var a = tree.GetOrAddTargetFrom(LabeledTransitionTree<char>.Root, 'a');
        var b = tree.GetOrAddTargetFrom(a, 'b');

        Assert.True(tree.TryTargetFrom(LabeledTransitionTree<char>.Root, 'a', out var foundA));
        Assert.Equal(a, foundA);
        Assert.True(tree.TryTargetFrom(a, 'b', out var foundB));
        Assert.Equal(b, foundB);
        Assert.False(tree.TryTargetFrom(a, 'c', out _));
    }

    [Fact]
    public void AnUnknownState_IsRefused()
    {
        var tree = new LabeledTransitionTree<char>();

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.TryTargetFrom(1, 'a', out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.GetOrAddTargetFrom(-1, 'a'));
    }
}
