using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The priority queue's laws, stated through IPriorityQueue so every witness answers the same suite
// (ARCHITECTURE 21.5: laws, not agreement): a drain releases every element pushed, each one outranked
// by none released after it; TryPeek reads exactly what the next TryPop removes; Count follows the
// pushes; an empty queue's try-forms answer false; and a generated sequence of interleaved pushes and
// pops agrees after every operation with an independently written list model, which finds the element
// no other outranks by scanning every element it holds. The contract leaves the priority order to the
// implementation, so a configuration names the order its witness ranks by, and the laws read it.
public abstract class PriorityQueueContractTests<TQueue, TOrder>
    where TQueue : IPriorityQueue<int, TOrder>
    where TOrder : struct, IHeapOrder<int>
{
    private const int ModelSeed = 2026;

    private const int ModelOperations = 400;

    private const int ModelValueRange = 50;

    private const int PushesPerPop = 2;

    // Repeated values included, so the laws hold where two elements tie.
    private static readonly int[] Values = [5, 3, 8, 1, 9, 3, 7, 2, 8];

    [Fact]
    public void Drain_EveryPushedElement_LeavesOutrankedByNoneReleasedAfterIt()
    {
        var drained = Drain(Filled());

        Assert.Equal(Values.Order(), drained.Order());
        Assert.All(Enumerable.Range(1, drained.Count - 1), position =>
            Assert.False(TOrder.HasPriority(drained[position], drained[position - 1])));
    }

    [Fact]
    public void TryPeek_IsWhatTheNextTryPopRemoves()
    {
        var queue = Filled();

        while (queue.TryPeek(out var peeked))
        {
            var countBefore = queue.Count;

            Assert.True(queue.TryPop(out var popped));
            Assert.Equal(peeked, popped);
            Assert.Equal(countBefore - 1, queue.Count);
        }
    }

    [Fact]
    public void Count_FollowsEveryPush()
    {
        var queue = Create();

        for (var pushed = 0; pushed < Values.Length; pushed++)
        {
            Assert.Equal(pushed, queue.Count);
            queue.Push(Values[pushed]);
        }

        Assert.Equal(Values.Length, queue.Count);
    }

    [Fact]
    public void Empty_TryFormsAnswerFalse_BeforeAnyPushAndAfterADrain()
    {
        var fresh = Create();
        var drained = Filled();
        Drain(drained);

        Assert.False(fresh.TryPeek(out _));
        Assert.False(fresh.TryPop(out _));
        Assert.False(drained.TryPeek(out _));
        Assert.False(drained.TryPop(out _));
    }

    [Fact]
    public void InterleavedOperations_AgreeWithAListModelAfterEveryOperation()
    {
        var queue = Create();
        var model = new List<int>();
        var random = new Random(ModelSeed);

        for (var operation = 0; operation < ModelOperations; operation++)
        {
            if (random.Next(PushesPerPop + 1) < PushesPerPop || model.Count == 0)
            {
                var value = random.Next(ModelValueRange);
                queue.Push(value);
                model.Add(value);
            }
            else
            {
                Assert.True(queue.TryPop(out var popped));
                Assert.Equal(ModelHighest(model), popped);
                model.Remove(popped);
            }

            Assert.Equal(model.Count, queue.Count);
        }
    }

    // A fresh, empty witness ranking by TOrder.
    protected abstract TQueue Create();

    // The model's answer, found by brute force: the element no other element outranks.
    private static int ModelHighest(List<int> model)
    {
        var highest = model[0];

        foreach (var candidate in model)
        {
            if (TOrder.HasPriority(candidate, highest))
            {
                highest = candidate;
            }
        }

        return highest;
    }

    private IPriorityQueue<int, TOrder> Filled()
    {
        var queue = Create();

        foreach (var value in Values)
        {
            queue.Push(value);
        }

        return queue;
    }

    private static List<int> Drain(IPriorityQueue<int, TOrder> queue)
    {
        var drained = new List<int>();

        while (queue.TryPop(out var item))
        {
            drained.Add(item);
        }

        return drained;
    }
}
