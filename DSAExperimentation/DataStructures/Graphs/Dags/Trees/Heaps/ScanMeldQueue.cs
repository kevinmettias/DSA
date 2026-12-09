using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// Melding with nothing but a list (program S; the problem-minimal arm of IMeldablePriorityQueue): push appends, a
// meld appends the other list, and peek and pop scan for the element no other outranks - O(1) push, O(m) meld and
// O(n) pop, with no node, rank or tree. It wins while the queue stays small, and the benchmark says where that
// stops.
/// <summary>A meldable priority queue kept as an unordered list, scanning for the highest-priority element.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TOrder">The static priority ordering.</typeparam>
public sealed class ScanMeldQueue<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, ScanMeldQueue<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    private readonly List<Element> _items = [];

    /// <inheritdoc/>
    public int Count => _items.Count;

    /// <inheritdoc/>
    public void Push(Element item) => _items.Add(item);

    /// <inheritdoc/>
    public bool TryPeek(out Element item)
    {
        if (_items.Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _items[BestPosition()];
        return true;
    }

    /// <inheritdoc/>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        var best = BestPosition();
        var last = _items.Count - 1;
        _items[best] = _items[last];
        _items.RemoveAt(last);
        return true;
    }

    /// <inheritdoc/>
    public void Meld(ScanMeldQueue<Element, TOrder> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, this))
        {
            throw new ArgumentException(QueueWorkspace.SelfMeldMessage, nameof(other));
        }

        _items.AddRange(other._items);
        other._items.Clear();
    }

    // The position of the element no other outranks.
    private int BestPosition()
    {
        var best = 0;

        for (var position = 1; position < _items.Count; position++)
        {
            if (TOrder.HasPriority(_items[position], _items[best]))
            {
                best = position;
            }
        }

        return best;
    }
}
