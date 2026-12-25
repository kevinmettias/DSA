using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The randomized meldable heap (program S; a dedicated arm of IMeldablePriorityQueue; Gambin and Malinowski): the
// leftist and skew heaps' merge with neither a stored rank nor an unconditional swap. The higher root stands above
// and the other heap merges into one of its two children, chosen by a coin, which keeps every path's expected length
// O(log n) whatever the sequence of operations - the balance is the coin's, where the leftist heap's is a rank and
// the skew heap's a swap. The coin is a fixed-seed xorshift, so a run is reproducible, and Height reads the longest
// path, so the coin's balance is a test rather than a promise.
/// <summary>A mergeable heap whose merge descends into a child chosen at random, expected O(log n).</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class RandomizedMeldableHeap<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, RandomizedMeldableHeap<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    // A nonzero start for the coin's xorshift state; the same for every heap, so a run is reproducible.
    private const uint CoinSeed = 1997;

    // The xorshift generator's shifts (Marsaglia's 13, 17, 5 triple for 32 bits).
    private const int FirstShift = 13;
    private const int SecondShift = 17;
    private const int ThirdShift = 5;

    private uint _coin = CoinSeed;

    private Node? _root;

    /// <summary>The number of elements in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element, expected O(log n).</summary>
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

    /// <summary>Removes the highest-priority element, expected O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item)
    {
        if (_root is not { } root)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = root.Value;
        _root = Merge(root.Left, root.Right);
        Count--;
        return true;
    }

    /// <inheritdoc/>
    public void Meld(RandomizedMeldableHeap<Element, TOrder> other)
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

    // The number of nodes on the longest path from the root, read without changing anything.
    internal int Height() => HeightOf(_root);

    private static int HeightOf(Node? node)
    {
        if (node is null)
        {
            return 0;
        }

        return 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));
    }

    // The higher-priority root stands above, and the other heap merges into the child the coin picks.
    private Node? Merge(Node? left, Node? right)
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

        MergeIntoChild(left, right);
        return left;
    }

    // The lower heap merges into the child of the upper root that the coin picks.
    private void MergeIntoChild(Node upper, Node lower)
    {
        if (IsHeads())
        {
            upper.Left = Merge(upper.Left, lower);
        }
        else
        {
            upper.Right = Merge(upper.Right, lower);
        }
    }

    // One flip of the coin: a 32-bit xorshift step, its lowest bit the side. It costs three shifts and three xors and
    // allocates nothing, where a seeded System.Random is the legacy generator - built per heap, and slow to draw from.
    private bool IsHeads()
    {
        _coin ^= _coin << FirstShift;
        _coin ^= _coin >> SecondShift;
        _coin ^= _coin << ThirdShift;
        return (_coin & 1) == 0;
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
