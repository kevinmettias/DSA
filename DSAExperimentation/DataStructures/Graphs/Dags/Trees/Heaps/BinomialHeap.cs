using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// The binomial heap (program S; a dedicated arm of IMeldablePriorityQueue): a forest holding at most one binomial
// tree of each order, a tree of order k being two of order k - 1 linked root to root, so the orders present are the
// binary digits of the count. Meld is binary addition - two trees of one order link and carry upward - O(log n) in
// the worst case, where the leftist and skew heaps merge right spines and the pairing heap links two roots and
// defers the work to pop. Push adds a tree of order zero, amortized O(1) as a counter's increment is; pop takes the
// best root and adds its children, one tree of each lower order, back in. The forest is indexed by order, so a tree
// finds its slot without a search and the roots need no list of their own. OrdersHeld reads the forest's orders, so
// the binary digits are a test rather than a promise.
/// <summary>A mergeable heap kept as at most one binomial tree per order, melding by binary addition.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class BinomialHeap<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, BinomialHeap<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    // The slot Best reports when the forest holds no tree.
    private const int NoTree = -1;

    private readonly List<Node?> _trees = [];

    /// <summary>The number of elements in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element, amortized O(1).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item)
    {
        Add(new Node(item));
        Count++;
    }

    /// <summary>Reads the highest-priority element without removing it, O(log n).</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item)
    {
        if (Best().Root is not { } root)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = root.Value;
        return true;
    }

    /// <summary>Removes the highest-priority element, O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item)
    {
        var (root, slot) = Best();

        if (root is null)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = root.Value;
        _trees[slot] = null;
        AddChildrenOf(root);
        Count--;
        return true;
    }

    // A removed root's children, one tree of each lower order, each put back in its slot.
    private void AddChildrenOf(Node root)
    {
        for (var child = root.Child; child is not null;)
        {
            var next = child.Sibling;
            child.Sibling = null;
            Add(child);
            child = next;
        }
    }

    /// <inheritdoc/>
    public void Meld(BinomialHeap<Element, TOrder> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, this))
        {
            throw new ArgumentException(QueueWorkspace.SelfMeldMessage, nameof(other));
        }

        foreach (var tree in other._trees)
        {
            if (tree is not null)
            {
                Add(tree);
            }
        }

        Count += other.Count;
        other._trees.Clear();
        other.Count = 0;
    }

    // The orders of the trees the forest holds, lowest first - the binary digits of the count.
    internal IEnumerable<int> OrdersHeld() => Enumerable.Range(0, _trees.Count).Where(order => _trees[order] is not null);

    // Puts a tree in its order's slot, linking it with the tree already there and carrying the result up a slot,
    // as binary addition carries.
    private void Add(Node tree)
    {
        var order = Reserve(tree.Order);

        while (_trees[order] is { } occupant)
        {
            _trees[order] = null;
            tree = Link(occupant, tree);
            order = Reserve(tree.Order);
        }

        _trees[order] = tree;
    }

    // Grows the forest until it has a slot for the order.
    private int Reserve(int order)
    {
        while (_trees.Count <= order)
        {
            _trees.Add(null);
        }

        return order;
    }

    // Two trees of one order become one of the next: the higher-priority root stands above, the other its first
    // child.
    private static Node Link(Node first, Node second)
    {
        if (TOrder.HasPriority(second.Value, first.Value))
        {
            (first, second) = (second, first);
        }

        second.Sibling = first.Child;
        first.Child = second;
        first.Order++;
        return first;
    }

    // The root no other root outranks and its slot; no root and NoTree when the forest holds no tree.
    private (Node? Root, int Slot) Best()
    {
        (Node? Root, int Slot) best = (null, NoTree);

        for (var slot = 0; slot < _trees.Count; slot++)
        {
            if (HasPriorityOverBest(_trees[slot], best.Root))
            {
                best = (_trees[slot], slot);
            }
        }

        return best;
    }

    // Whether a slot's tree outranks the best root found so far, any tree outranking none.
    private static bool HasPriorityOverBest(Node? tree, Node? best)
    {
        if (tree is null)
        {
            return false;
        }

        return best is null || TOrder.HasPriority(tree.Value, best.Value);
    }

    private sealed class Node(Element value)
    {
        public Element Value { get; } = value;

        public Node? Child { get; set; }

        public Node? Sibling { get; set; }

        public int Order { get; set; }
    }
}
