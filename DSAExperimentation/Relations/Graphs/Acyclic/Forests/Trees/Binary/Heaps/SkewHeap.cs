using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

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

    /// <inheritdoc/>
    public void Meld(SkewHeap<Element, TOrder> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, this))
        {
            throw new ArgumentException(QueueWorkspace.SelfMeldMessage, nameof(other));
        }

        _root = Merge(_root, other._root);
        Count += other.Count;
        other._root = null;
        other.Count = 0;
    }

    // The higher-priority root stands above; its right spine merges with the other heap, and the
    // children swap unconditionally - the swap, not a stored rank, is the balance. Only the average
    // merge is short: one may walk a spine as long as the heap is large, so the walk goes down the
    // spine in a loop and hangs each root where the swap would have put it, on the left of the last one.
    private static Node? Merge(Node? left, Node? right)
    {
        Node? root = null;
        Node? last = null;

        while (left is not null && right is not null)
        {
            if (TOrder.HasPriority(right.Value, left.Value))
            {
                (left, right) = (right, left);
            }

            Hang(left);
            last = left;
            left = last.Right;
            last.Right = last.Left;
        }

        Hang(left ?? right);
        return root;

        void Hang(Node? node)
        {
            if (last is null)
            {
                root = node;
            }
            else
            {
                last.Left = node;
            }
        }
    }

    // The tree as text, so that a heap composed from the shared merge can be said to build the same one.
    internal string Shape() => HeapShape.Of(_root, node => (node.Left, node.Right, (object?)node.Value));

    private sealed class Node(Element value)
    {
        public Element Value { get; } = value;

        public Node? Left { get; set; }

        public Node? Right { get; set; }
    }
}
