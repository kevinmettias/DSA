using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

// The review's heap family names further realizations of the priority-queue relation beside the array
// heaps; the pairing heap is the pointer-based one. Each node keeps its leftmost child and its next
// sibling, and the root outranks everything below it. Push and Meld link two roots, the loser becoming
// the winner's leftmost child - O(1). Pop removes the root and rebuilds one tree from its children by
// two passes: link them in pairs left to right, then fold the results right to left - O(log n)
// amortized. Meld is the capability no array heap has: two pairing heaps become one in O(1), the other
// left empty.
//
// The passes are iterative, over a scratch list reused across pops, so a long child list (n pushes in
// priority order leave the root with n - 1 children) costs no recursion depth. The order is the static
// TOrder, as for every witness of IPriorityQueue, so a min-pairing-heap cannot stand in for a max one.
/// <summary>A pointer-based heap that yields its highest-priority element first and melds with another in O(1).</summary>
/// <typeparam name="Element">The element type stored.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class PairingHeap<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, PairingHeap<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    private const string SelfMeldMessage = "A heap cannot meld with itself.";

    private readonly List<Node> _pairs = [];
    private Node? _root;

    /// <summary>The number of elements in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element in O(1).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item)
    {
        _root = Link(_root, new Node(item));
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

    /// <summary>Removes the highest-priority element and hands it back, in O(log n) amortized.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item)
    {
        if (_root is null)
        {
            // presumption: allow -- item is only meaningful when this returns true,
            // the standard TryGetValue/TryParse out-parameter contract this mirrors.
            item = default!;
            return false;
        }

        item = _root.Value;
        _root = MergeChildren(_root.Child);
        Count--;
        return true;
    }

    /// <summary>Moves every element of another heap into this one in O(1), leaving the other empty.</summary>
    /// <param name="other">The heap to absorb; it may not be this heap.</param>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="other"/> is this heap.</exception>
    public void Meld(PairingHeap<Element, TOrder> other)
    {
        ArgumentNullException.ThrowIfNull(other);

        if (ReferenceEquals(other, this))
        {
            throw new ArgumentException(SelfMeldMessage, nameof(other));
        }

        _root = Link(_root, other._root);
        Count += other.Count;
        other._root = null;
        other.Count = 0;
    }

    // Links two trees: the root TOrder ranks lower becomes the other's leftmost child. On a tie the
    // first stays on top.
    private static Node? Link(Node? first, Node? second)
    {
        if (first is null)
        {
            return second;
        }

        if (second is null)
        {
            return first;
        }

        var (winner, loser) = TOrder.HasPriority(second.Value, first.Value) ? (second, first) : (first, second);
        loser.Sibling = winner.Child;
        winner.Child = loser;
        return winner;
    }

    // The two-pass merge: link the children in pairs left to right, then fold the pairs right to left.
    private Node? MergeChildren(Node? child)
    {
        _pairs.Clear();

        while (child is not null)
        {
            var first = child;
            var second = child.Sibling;
            child = second?.Sibling;
            first.Sibling = null;

            if (second is not null)
            {
                second.Sibling = null;
            }

            _pairs.Add(Link(first, second)!);
        }

        Node? merged = null;

        for (var index = _pairs.Count - 1; index >= 0; index--)
        {
            merged = Link(_pairs[index], merged);
        }

        _pairs.Clear();
        return merged;
    }

    private sealed class Node(Element value)
    {
        public Element Value { get; } = value;

        public Node? Child { get; set; }

        public Node? Sibling { get; set; }
    }
}
