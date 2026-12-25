using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;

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
    private MeldedTree<Element, Node, PairedMeld> _tree = new(new());

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _tree.Count;

    /// <summary>Adds an element in O(1).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item) => _tree.Push(item);

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item) => _tree.TryPeek(out item);

    /// <summary>Removes the highest-priority element and hands it back, in O(log n) amortized.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item) => _tree.TryPop(out item);

    /// <summary>Moves every element of another heap into this one in O(1), leaving the other empty.</summary>
    /// <param name="other">The heap to absorb; it may not be this heap.</param>
    /// <exception cref="ArgumentNullException"><paramref name="other"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="other"/> is this heap.</exception>
    public void Meld(PairingHeap<Element, TOrder> other)
    {
        QueueWorkspace.RequireAnother(this, other);
        _tree.TakeFrom(ref other._tree);
    }

    private readonly struct PairedMeld() : ITreeMeld<Node, Element>
    {
        // The linked pairs of one pass, lent to every pop so that none of them allocates.
        private readonly List<Node> _pairs = [];

        public static Node NodeOf(Element value) => new(value);

        public static Element ValueOf(Node node) => node.Value;

        // Links two trees: the root TOrder ranks lower becomes the other's leftmost child. On a tie the
        // first stays on top.
        public Node? Merge(Node? first, Node? second)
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

        // The two-pass merge of the children of a root that leaves: link the children in pairs left to right, then
        // fold the pairs right to left.
        public Node? WithoutRoot(Node root)
        {
            var child = root.Child;
            _pairs.Clear();

            while (child is not null)
            {
                var first = child;
                var second = child.Sibling;
                child = second?.Sibling;
                _pairs.Add(Merge(first, second)!);
            }

            Node? merged = null;

            for (var index = _pairs.Count - 1; index >= 0; index--)
            {
                merged = Merge(_pairs[index], merged);
            }

            _pairs.Clear();

            // Whichever lost a merge has a new sibling. The one that lost none still names the old one, which nobody
            // reads and which would keep an element in memory after it has left the heap.
            if (merged is not null)
            {
                merged.Sibling = null;
            }

            return merged;
        }
    }

    private sealed class Node(Element value)
    {
        public Element Value { get; } = value;

        public Node? Child { get; set; }

        public Node? Sibling { get; set; }
    }
}
