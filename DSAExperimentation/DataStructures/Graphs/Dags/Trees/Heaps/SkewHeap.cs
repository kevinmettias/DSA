using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// The review's heaps row (the architecture review of 2026-12-04) asks for mergeable configurations;
// P2.51 built the leftist heap's rank-maintained merge, and the skew heap is its simpler sibling: no
// rank per node, and every merge swaps the children unconditionally. The swap is what balances it -
// amortized O(log n), proved by the potential of its right spines rather than by a stored invariant -
// which makes it the second configuration the mergeable axis is compared on.
//
// The ordering is the same static TOrder argument the other priority queues take, so min and max are
// the same type with a different argument.
/// <summary>A mergeable heap whose merge swaps children unconditionally, amortized O(log n).</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class SkewHeap<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, SkewHeap<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    private const string SelfMeldMessage = "A heap cannot meld with itself.";

    private Node? _root;

    /// <summary>The number of elements in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element, amortized O(log n).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item)
    {
        _root = Merge(new Node(item), _root);
        Count++;
    }

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item)
    {
        if (_root is null)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _root.Value;
        return true;
    }

    /// <summary>Removes the highest-priority element, amortized O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        _root = Merge(_root!.Left, _root.Right);
        Count--;
        return true;
    }

    /// <summary>Melds another heap into this one, emptying it.</summary>
    /// <param name="other">The heap whose elements join this one; it is left empty, and may not be this heap.</param>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="other"/> is this heap, which merging with itself would empty.</exception>
    public void Meld(SkewHeap<Element, TOrder> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, this))
        {
            throw new ArgumentException(SelfMeldMessage, nameof(other));
        }

        _root = Merge(_root, other._root);
        Count += other.Count;
        other._root = null;
        other.Count = 0;
    }

    // The higher-priority root stands above; its right spine merges with the other heap, and the
    // children swap unconditionally - the swap, not a stored rank, is the balance.
    private static Node? Merge(Node? left, Node? right)
    {
        if (left is null)
        {
            return right;
        }

        if (right is null)
        {
            return left;
        }

        if (TOrder.HasPriority(right.Value, left.Value))
        {
            (left, right) = (right, left);
        }

        left.Right = Merge(left.Right, right);
        (left.Left, left.Right) = (left.Right, left.Left);
        return left;
    }

    private sealed class Node(Element value)
    {
        public Element Value { get; } = value;

        public Node? Left { get; set; }

        public Node? Right { get; set; }
    }
}
