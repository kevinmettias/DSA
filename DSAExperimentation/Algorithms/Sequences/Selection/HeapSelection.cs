using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Algorithms.Sequences.Selection;

// Top-k selection by a bounded priority queue: hold the best k seen so far, with the worst of them on
// top, so each new value is compared with one element and replaces it only when it ranks better.
// O(n log k) time and O(k) space, against O(n log n) for sorting everything - the choice when k is
// small beside n or the values arrive as a stream.
//
// The queue is the algorithm's requirement, so it is a type argument over IPriorityQueue: the queue's
// order puts the worst kept value on top, which makes the selection "the k values the order releases
// last" - under a minimum-first order, the k largest; under a maximum-first order, the k smallest. The
// overload without a queue composes a binary DaryHeap over a FixedIndexedBuffer of exactly k slots: the
// queue never holds more than k, so a fixed workspace is all it needs, and a caller that selects many
// times can pass its own heap over its own array and allocate nothing per call.
//
// Ties keep the value already held: a new value replaces the top only when the top strictly outranks
// it, so among equal values the earliest k are kept.
/// <summary>Selects the k values a priority order releases last, by holding k of them in a priority queue.</summary>
public static class HeapSelection
{
    private const string QueueNotEmptyMessage = "The queue must start empty.";

    /// <summary>
    /// Selects the k values <c>TOrder</c> releases last - under a minimum-first order the k largest - keeping
    /// them in a heap of exactly k slots.
    /// </summary>
    /// <param name="values">The values to select from.</param>
    /// <param name="k">How many values to keep, at least 0.</param>
    /// <returns>The selected values, at most <paramref name="k"/> of them, in the order <c>TOrder</c> releases them.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="k"/> is negative.</exception>
    public static Element[] Select<Element, TOrder>(ReadOnlySpan<Element> values, int k)
        where TOrder : struct, IHeapOrder<Element>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        return Keep<Element, TOrder, DaryHeap<Element, TOrder, BinaryHeapIndex, FixedIndexedBuffer<Element>>>(
            values, k, new(new BinaryHeapIndex(), new FixedIndexedBuffer<Element>(new Element[k])));
    }

    /// <summary>
    /// Selects the k values <c>TOrder</c> releases last - under a minimum-first order the k largest - keeping
    /// them in a caller-chosen priority queue, which is left empty.
    /// </summary>
    /// <param name="values">The values to select from.</param>
    /// <param name="k">How many values to keep, at least 0.</param>
    /// <param name="queue">An empty queue that never needs to hold more than <paramref name="k"/> values.</param>
    /// <returns>The selected values, at most <paramref name="k"/> of them, in the order <c>TOrder</c> releases them.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="k"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="queue"/> already holds values.</exception>
    public static Element[] Select<Element, TOrder, TQueue>(ReadOnlySpan<Element> values, int k, TQueue queue)
        where TOrder : struct, IHeapOrder<Element>
        where TQueue : class, IPriorityQueue<Element, TOrder>
    {
        ArgumentOutOfRangeException.ThrowIfNegative(k);

        if (queue.Count != 0)
        {
            throw new ArgumentException(QueueNotEmptyMessage, nameof(queue));
        }

        return Keep<Element, TOrder, TQueue>(values, k, queue);
    }

    private static Element[] Keep<Element, TOrder, TQueue>(ReadOnlySpan<Element> values, int k, TQueue queue)
        where TOrder : struct, IHeapOrder<Element>
        where TQueue : class, IPriorityQueue<Element, TOrder>
    {
        if (k == 0)
        {
            return [];
        }

        foreach (var value in values)
        {
            if (queue.Count < k)
            {
                queue.Push(value);
            }
            else if (queue.TryPeek(out var top) && TOrder.HasPriority(top, value))
            {
                _ = queue.TryPop(out _);
                queue.Push(value);
            }
        }

        var selected = new Element[queue.Count];

        for (var index = 0; index < selected.Length; index++)
        {
            _ = queue.TryPop(out selected[index]);
        }

        return selected;
    }
}
