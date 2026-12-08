using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// The review's heaps row (the architecture review of 2026-12-04) lists mergeable configurations among
// a priority queue's choices. The leftist heap is the one whose merge is its primitive: every node
// keeps a null-path length (its rank), a merge recurses down the right spine and swaps children so the
// left spine is never shorter, and insert, pop and meld all read as one merge. It is the linked,
// persistent-friendly complement to Heap and DaryHeap's array layout, and the third witness the
// priority-queue contract earns.
//
// The ordering is the same static TOrder argument the array heaps take, so min and max configurations
// are the same type with a different argument, and no runtime comparer object exists.
/// <summary>A mergeable heap over a static priority order, merging in O(log n) by null-path ranks.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class LeftistHeap<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, LeftistHeap<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    private const string SelfMeldMessage = "A heap cannot meld with itself.";

    private Node? _root;

    /// <summary>The number of elements in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element in O(log n).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item)
    {
        _root = Merge(_root, new Node(item));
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

    /// <summary>Removes the highest-priority element in O(log n).</summary>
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
    public void Meld(LeftistHeap<Element, TOrder> other)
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
    // children swap so the left child's rank is never smaller. A null child has rank 0.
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

        if (RankOf(left.Left) < RankOf(left.Right))
        {
            (left.Left, left.Right) = (left.Right, left.Left);
        }

        left.Rank = RankOf(left.Right) + 1;
        return left;
    }

    private static int RankOf(Node? node) => node?.Rank ?? 0;

    private sealed class Node(Element value)
    {
        public Element Value { get; } = value;

        public int Rank { get; set; }

        public Node? Left { get; set; }

        public Node? Right { get; set; }
    }
}
