using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The general indexed heap (program S; the injected arm of IIndexedPriorityQueue): IndexedHeap's maintenance over
// any complete tree, its shape a witness - the binary index, or a d-ary one, where a wider tree makes a decrease-key
// cheaper (fewer levels to rise) and a pop dearer (more children to compare). Dijkstra on a dense graph performs a
// decrease-key per edge and a pop per vertex, which is the trade a wider tree takes. IndexedHeap is its
// specialization: replaces IndexedTreeHeap<TPriority, TOrder, BinaryHeapIndex> and binds the shape, writing the
// binary parent and child arithmetic inline.
/// <summary>A priority queue over dense integer keys, kept in a complete tree of any branching factor.</summary>
/// <typeparam name="TPriority">The priority type.</typeparam>
/// <typeparam name="TOrder">The order the highest priority is chosen by.</typeparam>
/// <typeparam name="TIndex">The complete tree's shape.</typeparam>
public sealed class IndexedTreeHeap<TPriority, TOrder, TIndex> : IIndexedPriorityQueue<int, TPriority, TOrder>
    where TOrder : struct, IHeapOrder<TPriority>
    where TIndex : struct, ICompleteTreeIndex
{
    private const string PresentMessage = "The key is already in the heap.";
    private const string AbsentMessage = "The key is not in the heap.";

    private readonly TIndex _shape;
    private readonly int[] _keyAt;
    private readonly int[] _positionOf;
    private readonly TPriority[] _priorityOf;

    /// <inheritdoc/>
    public int Count { get; private set; }

    /// <summary>Builds an empty heap over the keys 0 to capacity - 1.</summary>
    /// <param name="capacity">The number of keys.</param>
    /// <param name="shape">The complete tree's shape.</param>
    public IndexedTreeHeap(int capacity, TIndex shape)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _shape = shape;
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
        Place(key, Count);
        Count++;
        SiftUp(Count - 1);
    }

    /// <inheritdoc/>
    public void Update(int key, TPriority priority)
    {
        if (!Contains(key))
        {
            throw new ArgumentException(AbsentMessage, nameof(key));
        }

        _priorityOf[key] = priority;
        SiftUp(_positionOf[key]);
        SiftDown(_positionOf[key]);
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

        key = _keyAt[0];
        priority = _priorityOf[key];

        return true;
    }

    /// <inheritdoc/>
    public bool TryPop(out int key, out TPriority priority)
    {
        if (!TryPeek(out key, out priority))
        {
            return false;
        }

        Count--;
        Place(_keyAt[Count], 0);
        _positionOf[key] = IndexedQueueConstants.Absent;

        if (Count > 0)
        {
            SiftDown(0);
        }

        return true;
    }

    private void Place(int key, int position)
    {
        _keyAt[position] = key;
        _positionOf[key] = position;
    }

    private bool HasPriorityOver(int position, int other) => TOrder.HasPriority(_priorityOf[_keyAt[position]], _priorityOf[_keyAt[other]]);

    private void Swap(int first, int second)
    {
        var key = _keyAt[first];
        Place(_keyAt[second], first);
        Place(key, second);
    }

    private void SiftUp(int position)
    {
        while (position > 0)
        {
            var parent = _shape.Parent(position);

            if (!HasPriorityOver(position, parent))
            {
                return;
            }

            Swap(position, parent);
            position = parent;
        }
    }

    // Down while a child outranks the node, swapping it with the child that outranks the rest.
    private void SiftDown(int position)
    {
        var best = BestChildOrSelf(position);

        while (best != position)
        {
            Swap(position, best);
            position = best;
            best = BestChildOrSelf(position);
        }
    }

    // The position among a node and its children that outranks the rest.
    private int BestChildOrSelf(int position)
    {
        var first = _shape.FirstChild(position);
        var end = Math.Min(Count, first + _shape.BranchingFactor);
        var best = position;

        for (var child = first; child < end; child++)
        {
            if (HasPriorityOver(child, best))
            {
                best = child;
            }
        }

        return best;
    }
}
