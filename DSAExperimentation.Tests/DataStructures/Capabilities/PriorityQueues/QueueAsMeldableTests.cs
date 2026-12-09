using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The general meld moves the smaller queue's elements into the larger whichever side calls it, and that rule is a
// cost, not an answer, so the cases count the pushes a meld makes into a heap that counts them: melding either way
// round moves only the smaller queue's elements. The contract suites hold the answers.
public sealed partial class QueueAsMeldableTests
{
    private const int Small = 3;
    private const int Large = 100;

    [Fact]
    public void Meld_ASmallerOther_MovesOnlyItsElements()
    {
        var (queue, other) = (Filled(Large), Filled(Small));
        PushCountingHeap.Pushes = 0;

        queue.Meld(other);

        Assert.Equal((Small, Large + Small), (PushCountingHeap.Pushes, queue.Count));
    }

    [Fact]
    public void Meld_ALargerOther_MovesOnlyThisQueuesElements()
    {
        var (queue, other) = (Filled(Small), Filled(Large));
        PushCountingHeap.Pushes = 0;

        queue.Meld(other);

        Assert.Equal((Small, Large + Small), (PushCountingHeap.Pushes, queue.Count));
    }

    [Fact]
    public void TryPop_AfterPushes_ReleasesInTheQueuesOrder()
    {
        var queue = new QueueAsMeldable<int, MaxHeapOrder<int>, Heap<int, MaxHeapOrder<int>>>();

        foreach (var value in new[] { 4, 9, 1 })
        {
            queue.Push(value);
        }

        Assert.True(queue.TryPop(out var first));
        Assert.Equal(9, first);
    }

    [Fact]
    public void TryPeek_AnEmptyQueue_IsFalse() =>
        Assert.False(new QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>().TryPeek(out _));

    [Fact]
    public void Push_OntoAnEmptyQueue_IsWhatTryPeekReads()
    {
        var queue = new QueueAsMeldable<int, MinHeapOrder<int>, Heap<int, MinHeapOrder<int>>>();

        queue.Push(Large);

        Assert.True(queue.TryPeek(out var best));
        Assert.Equal(Large, best);
    }

    [Fact]
    public void Count_IsTheElementsHeld() => Assert.Equal(Small, Filled(Small).Count);

    private static QueueAsMeldable<int, MinHeapOrder<int>, PushCountingHeap> Filled(int count)
    {
        var queue = new QueueAsMeldable<int, MinHeapOrder<int>, PushCountingHeap>();

        for (var value = 0; value < count; value++)
        {
            queue.Push(value);
        }

        return queue;
    }
}
