using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The shared refusal behind ICompleteTreeHeap.ElementAt (program S, R4): a position inside the tree passes,
// and one before the root or at or past the count is refused with the offending position.
public sealed partial class QueueWorkspaceTests
{
    private const int Count = 3;

    [Fact]
    public void RequirePosition_AtTheRootAndTheLastPosition_Passes()
    {
        var atRoot = Record.Exception(() => QueueWorkspace.RequirePosition(0, Count));
        var atLast = Record.Exception(() => QueueWorkspace.RequirePosition(Count - 1, Count));

        Assert.Null(atRoot);
        Assert.Null(atLast);
    }

    [Fact]
    public void RequirePosition_BeforeTheRootOrAtTheCount_IsRefused()
    {
        var beforeRoot = Assert.Throws<ArgumentOutOfRangeException>(() => QueueWorkspace.RequirePosition(-1, Count));
        var atCount = Assert.Throws<ArgumentOutOfRangeException>(() => QueueWorkspace.RequirePosition(Count, Count));

        Assert.Equal(-1, beforeRoot.ActualValue);
        Assert.Equal(Count, atCount.ActualValue);
    }
}
