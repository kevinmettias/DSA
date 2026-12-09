using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// The problem-minimal indexed priority queue (program S, rung 7; IIndexedPriorityQueue): the held keys kept in an
// unordered list with each key's place in it, a push or an update O(1) and a peek or a pop a scan of the held keys -
// the frontier of the textbook O(V^2) Dijkstra, which beats every heap on a dense graph, where decrease-keys
// outnumber pops by the average degree and a heap pays O(log V) for each.
/// <summary>A priority queue over dense integer keys whose highest priority is found by scanning.</summary>
/// <typeparam name="TPriority">The priority type.</typeparam>
/// <typeparam name="TOrder">The order the highest priority is chosen by.</typeparam>
public sealed class ScanIndexedQueue<TPriority, TOrder> : IIndexedPriorityQueue<int, TPriority, TOrder>
    where TOrder : struct, IHeapOrder<TPriority>
{
    private const string PresentMessage = "The key is already in the queue.";
    private const string AbsentMessage = "The key is not in the queue.";

    private readonly int[] _keyAt;
    private readonly int[] _positionOf;
    private readonly TPriority[] _priorityOf;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Builds an empty queue over the keys 0 to capacity - 1.</summary>
    /// <param name="capacity">The number of keys.</param>
    public ScanIndexedQueue(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _keyAt = new int[capacity];
        _positionOf = new int[capacity];
        _priorityOf = new TPriority[capacity];
        Array.Fill(_positionOf, IndexedQueueConstants.Absent);
    }

    /// <inheritdoc/>
    public void Clear()
    {
        for (var position = 0; position < Count; position++)
        {
            _positionOf[_keyAt[position]] = IndexedQueueConstants.Absent;
        }

        Count = 0;
    }

    /// <inheritdoc/>
    public bool Contains(int key) => _positionOf[key] != IndexedQueueConstants.Absent;

    /// <inheritdoc/>
    public TPriority PriorityOf(int key)
    {
        if (!Contains(key))
        {
            throw new ArgumentException(AbsentMessage, nameof(key));
        }

        return _priorityOf[key];
    }

    /// <inheritdoc/>
    public void Push(int key, TPriority priority)
    {
        if (Contains(key))
        {
            throw new ArgumentException(PresentMessage, nameof(key));
        }

        _priorityOf[key] = priority;
        _keyAt[Count] = key;
        _positionOf[key] = Count;
        Count++;
    }

    /// <inheritdoc/>
    public void Update(int key, TPriority priority)
    {
        if (!Contains(key))
        {
            throw new ArgumentException(AbsentMessage, nameof(key));
        }

        _priorityOf[key] = priority;
    }

    /// <inheritdoc/>
    public bool TryPeek(out int key, out TPriority priority)
    {
        if (Count == 0)
        {
            key = 0;
            // presumption: allow -- priority is only meaningful when this returns true, the TryGetValue
            // out-parameter contract IndexedHeap's TryPeek also mirrors.
            priority = default!;

            return false;
        }

        key = _keyAt[BestPosition()];
        priority = _priorityOf[key];

        return true;
    }

    // The held key of highest priority, scanned.
    private int BestPosition()
    {
        var best = 0;

        for (var position = 1; position < Count; position++)
        {
            if (TOrder.HasPriority(_priorityOf[_keyAt[position]], _priorityOf[_keyAt[best]]))
            {
                best = position;
            }
        }

        return best;
    }

    /// <inheritdoc/>
    public bool TryPop(out int key, out TPriority priority)
    {
        if (!TryPeek(out key, out priority))
        {
            return false;
        }

        var position = _positionOf[key];
        Count--;
        _keyAt[position] = _keyAt[Count];
        _positionOf[_keyAt[position]] = position;
        _positionOf[key] = IndexedQueueConstants.Absent;

        return true;
    }
}
