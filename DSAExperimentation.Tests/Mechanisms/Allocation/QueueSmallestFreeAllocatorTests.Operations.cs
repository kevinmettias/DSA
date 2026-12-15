using DSAExperimentation.Mechanisms.Allocation;
using MinQueue = DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps.PairingHeap<int, DSAExperimentation.DataStructures.Capabilities.PriorityQueues.MinHeapOrder<int>>;
using Queue = DSAExperimentation.DataStructures.Capabilities.PriorityQueues.IPriorityQueue<int, DSAExperimentation.DataStructures.Capabilities.PriorityQueues.MinHeapOrder<int>>;

namespace DSAExperimentation.Tests.Mechanisms.Allocation;

// The bound the arm states in its injected queue's operations (the review of 2026-12-09, its §6E), counted: over a
// seeded script of allocations and releases, an allocation pops the queue at most once and a release pushes it at most
// once, and neither makes any other call. Each bound is reached, so the script exercises it.
public sealed partial class QueueSmallestFreeAllocatorTests
{
    private const int ScriptSeed = 6;

    [Fact]
    public void TryAllocate_OverAScript_PopsTheQueueAtMostOnce() =>
        Assert.Equal(new Dictionary<string, int> { [nameof(Queue.TryPop)] = 1 }, MostCallsPerStep().Allocation);

    [Fact]
    public void TryRelease_OverAScript_PushesTheQueueAtMostOnce() =>
        Assert.Equal(new Dictionary<string, int> { [nameof(Queue.Push)] = 1 }, MostCallsPerStep().Release);

    private static StepMaxima MostCallsPerStep()
    {
        var queue = new CountingQueue();

        return SmallestFreeSteps.MostCalls(new QueueSmallestFreeAllocator<CountingQueue>(0, queue), queue.Counter, ScriptSeed);
    }

    // A pairing heap that counts the calls made on it.
    private sealed class CountingQueue : Queue
    {
        private readonly MinQueue _queue = new();

        public CallCounter Counter { get; } = new();

        int Queue.Count => _queue.Count;

        void Queue.Push(int item)
        {
            Counter.Count(nameof(Queue.Push));
            _queue.Push(item);
        }

        bool Queue.TryPeek(out int item)
        {
            Counter.Count(nameof(Queue.TryPeek));

            return _queue.TryPeek(out item);
        }

        bool Queue.TryPop(out int item)
        {
            Counter.Count(nameof(Queue.TryPop));

            return _queue.TryPop(out item);
        }
    }
}
