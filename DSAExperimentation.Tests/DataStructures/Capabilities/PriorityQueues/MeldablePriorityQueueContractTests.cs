using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// Meld's laws (IMeldablePriorityQueue; program S, S11), held by the three linked heaps, each under both
// orders. Two queues built from random pushes, with ties, meld into one that releases their union in
// order while the other is left empty and usable; melding with an empty queue, either way round, changes
// nothing; melding a queue with itself, which emptied the leftist and skew heaps before the contract, is
// refused and leaves it whole; a null partner is refused.
public abstract class MeldablePriorityQueueContractTests<TQueue, TOrder>
    where TQueue : IMeldablePriorityQueue<int, TOrder, TQueue>
    where TOrder : struct, IHeapOrder<int>
{
    private const int Seed = 2026;
    private const int Runs = 100;
    private const int LongestQueue = 60;
    private const int Values = 20;

    [Fact]
    public void Meld_ReleasesTheUnionInOrder_AndLeavesTheOtherEmptyAndUsable()
    {
        var random = new Random(Seed);

        for (var run = 0; run < Runs; run++)
        {
            var (left, right) = (RandomValues(random), RandomValues(random));
            var queue = Filled(left);
            var other = Filled(right);

            queue.Meld(other);

            Assert.Equal(left.Length + right.Length, queue.Count);
            Assert.Equal(0, other.Count);
            Assert.False(other.TryPeek(out _));
            Assert.Equal(Ordered(left.Concat(right)), Drain(queue));

            other.Push(left.Length);
            Assert.True(other.TryPop(out var reused));
            Assert.Equal(left.Length, reused);
        }
    }

    [Fact]
    public void Meld_WithAnEmptyQueue_EitherWayRound_ChangesNothing()
    {
        var values = RandomValues(new Random(Seed + 1));
        var full = Filled(values);
        full.Meld(Create());

        var empty = Create();
        empty.Meld(Filled(values));

        Assert.Equal(Ordered(values), Drain(full));
        Assert.Equal(Ordered(values), Drain(empty));
    }

    [Fact]
    public void Meld_WithItself_IsRefused_AndLeavesTheQueueWhole()
    {
        var values = RandomValues(new Random(Seed + 2));
        var queue = Filled(values);

        Assert.Throws<ArgumentException>(() => queue.Meld(queue));
        Assert.Equal(values.Length, queue.Count);
        Assert.Equal(Ordered(values), Drain(queue));
    }

    [Fact]
    public void Meld_WithNull_IsRefused() =>
        Assert.Throws<ArgumentNullException>(() => Create().Meld(default!));

    protected abstract TQueue Create();

    // The release order the contract promises: TOrder's ranking, ties in any order, so the comparison is
    // of priorities, which for plain ints are the values themselves.
    private static List<int> Ordered(IEnumerable<int> values)
    {
        var queue = new Heap<int, TOrder>();

        foreach (var value in values)
        {
            queue.Push(value);
        }

        return Drain(queue);
    }

    private static List<int> Drain(IPriorityQueue<int, TOrder> queue)
    {
        var released = new List<int>();

        while (queue.TryPop(out var value))
        {
            released.Add(value);
        }

        return released;
    }

    private TQueue Filled(int[] values)
    {
        var queue = Create();

        foreach (var value in values)
        {
            queue.Push(value);
        }

        return queue;
    }

    private static int[] RandomValues(Random random) =>
        [.. Enumerable.Range(0, random.Next(1, LongestQueue)).Select(_ => random.Next(Values))];
}

public sealed class PairingHeapMeldByMinimum : MeldablePriorityQueueContractTests<PairingHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
{
    protected override PairingHeap<int, MinHeapOrder<int>> Create() => new();
}

public sealed class PairingHeapMeldByMaximum : MeldablePriorityQueueContractTests<PairingHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
{
    protected override PairingHeap<int, MaxHeapOrder<int>> Create() => new();
}

public sealed class LeftistHeapMeldByMinimum : MeldablePriorityQueueContractTests<LeftistHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
{
    protected override LeftistHeap<int, MinHeapOrder<int>> Create() => new();
}

public sealed class LeftistHeapMeldByMaximum : MeldablePriorityQueueContractTests<LeftistHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
{
    protected override LeftistHeap<int, MaxHeapOrder<int>> Create() => new();
}

public sealed class SkewHeapMeldByMinimum : MeldablePriorityQueueContractTests<SkewHeap<int, MinHeapOrder<int>>, MinHeapOrder<int>>
{
    protected override SkewHeap<int, MinHeapOrder<int>> Create() => new();
}

public sealed class SkewHeapMeldByMaximum : MeldablePriorityQueueContractTests<SkewHeap<int, MaxHeapOrder<int>>, MaxHeapOrder<int>>
{
    protected override SkewHeap<int, MaxHeapOrder<int>> Create() => new();
}
