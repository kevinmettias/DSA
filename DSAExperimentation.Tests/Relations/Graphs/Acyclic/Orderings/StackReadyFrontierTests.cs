using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Orderings;

// The LIFO frontier's own members: a release goes ahead of the ready nodes, a take answers false when none is ready, the
// count follows releases, and a stack that is not empty is refused. ReadyFrontierArmsTests sorts a graph through it.
public sealed partial class StackReadyFrontierTests
{
    [Fact]
    public void Release_TwoNodes_AreTakenLastReadyFirst()
    {
        var frontier = new StackReadyFrontier<int, DsaStack>(new());
        frontier.Release(4);
        frontier.Release(2);
        frontier.TryTakeNext(out var first);

        Assert.Equal(2, first);
    }

    [Fact]
    public void TryTakeNext_NothingReady_IsFalse() => Assert.False(new StackReadyFrontier<int, DsaStack>(new()).TryTakeNext(out _));

    [Fact]
    public void Count_AfterTwoReleases_IsTwo()
    {
        var frontier = new StackReadyFrontier<int, DsaStack>(new());
        frontier.Release(4);
        frontier.Release(2);

        Assert.Equal(2, frontier.Count);
    }

    [Fact]
    public void Constructor_AStackHoldingANode_Throws()
    {
        var stack = new DsaStack();
        stack.Push(1);

        Assert.Throws<ArgumentException>(() => new StackReadyFrontier<int, DsaStack>(stack));
    }
}
