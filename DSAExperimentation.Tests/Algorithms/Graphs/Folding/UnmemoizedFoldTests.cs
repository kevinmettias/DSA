using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding;

// The tree tier's policy for the iterative fold (program S, S14): it remembers nothing it is given, opens
// every vertex, and never aborts, since a tree reaches each vertex once.
public sealed partial class UnmemoizedFoldTests
{
    [Fact]
    public void TryRecall_RemembersNothing() =>
        Assert.False(default(UnmemoizedFold<int, long>).TryRecall(7, out _));

    [Fact]
    public void Close_KeepsNothing_ForALaterRecall()
    {
        var memo = default(UnmemoizedFold<int, long>);
        memo.Close(7, 42);

        Assert.False(memo.TryRecall(7, out _));
    }

    [Fact]
    public void TryOpen_NeverRefuses()
    {
        var memo = default(UnmemoizedFold<int, long>);

        Assert.True(memo.TryOpen(7));
        Assert.True(memo.TryOpen(7));
    }

    [Fact]
    public void Aborted_StaysFalse()
    {
        var memo = default(UnmemoizedFold<int, long>);
        memo.TryOpen(7);

        Assert.False(memo.Aborted);
    }
}
