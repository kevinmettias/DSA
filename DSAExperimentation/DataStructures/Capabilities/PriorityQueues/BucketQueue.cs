using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

// The review's heap family lists bucket queues among the priority-queue realizations: elements filed in
// buckets by a non-negative integer key, and a cursor at the lowest bucket that may hold anything. Push
// files an element and lowers the cursor if its key is lower - O(1). Pop advances the cursor past empty
// buckets and takes an element from the first non-empty one - O(1) plus the gap it skips, so a run of
// pops costs at most the largest key in total while keys only grow (Dial's algorithm: Dijkstra over
// small integer weights, where the frontier's keys never fall below the last one popped).
//
// It is a witness of IPriorityQueue through TKey: the queue ranks by the key alone, which agrees with
// TOrder by IBucketKey's precondition law, so the static order is still part of the type and a bucket
// queue stands in exactly where a heap of the same order does. Memory is one bucket per key up to the
// largest pushed. Equal keys leave in an order the queue chooses, as the contract allows.
/// <summary>A priority queue that files elements in buckets by a small non-negative integer key.</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
/// <typeparam name="TOrder">The static priority ordering, which <c>TKey</c> must agree with.</typeparam>
/// <typeparam name="TKey">The projection to the integer key each element is filed under.</typeparam>
public sealed class BucketQueue<Element, TOrder, TKey> : IPriorityQueue<Element, TOrder>
    where TOrder : struct, IHeapOrder<Element>
    where TKey : struct, IBucketKey<Element>
{
    private const string NegativeKeyMessage = "A bucket queue's keys must be non-negative.";

    private readonly List<List<Element>> _buckets = [];
    private int _cursor;

    /// <summary>The number of elements in the queue.</summary>
    public int Count { get; private set; }

    /// <summary>Files an element under its key in O(1), growing the buckets to reach it.</summary>
    /// <param name="item">The element to add.</param>
    /// <exception cref="ArgumentOutOfRangeException">The element's key is negative.</exception>
    public void Push(Element item)
    {
        var key = TKey.Key(item);

        if (key < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(item), key, NegativeKeyMessage);
        }

        while (_buckets.Count <= key)
        {
            _buckets.Add([]);
        }

        _buckets[key].Add(item);
        _cursor = Count == 0 ? key : Math.Min(_cursor, key);
        Count++;
    }

    /// <summary>Reads a lowest-key element without removing it.</summary>
    /// <param name="item">A lowest-key element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when the queue holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item)
    {
        if (Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        var bucket = LowestBucket();
        item = bucket[^1];
        return true;
    }

    /// <summary>Removes a lowest-key element and hands it back.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the queue is empty.</param>
    /// <returns>true when an element was removed; false when the queue is empty.</returns>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        var bucket = _buckets[_cursor];
        bucket.RemoveAt(bucket.Count - 1);
        Count--;
        return true;
    }

    // Advances the cursor past empty buckets; the queue is not empty, so a non-empty bucket lies ahead.
    private List<Element> LowestBucket()
    {
        while (_buckets[_cursor].Count == 0)
        {
            _cursor++;
        }

        return _buckets[_cursor];
    }
}
