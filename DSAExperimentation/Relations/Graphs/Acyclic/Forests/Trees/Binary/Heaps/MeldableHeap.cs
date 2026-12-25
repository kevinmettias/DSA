using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// A meldable priority queue that is nothing but a merge and a choice (Program Y, proof D). Push merges a
// new node into the root, pop merges the root's two children, and meld merges the two roots and empties
// the other heap: the three callers of the merge that LeftistHeap, SkewHeap and RandomizedMeldableHeap
// each have a copy of. Composed with RankedMeld, SwappedMeld or CoinMeld it is each of those three, which
// the tests check by comparing both the elements released and the shape of the tree they are released
// from.
//
// The node type is a parameter and not a field layout, because the rank is a node's business: composed
// with SwappedMeld over MeldNode, a skew heap stores no rank, and the compiler, not a comment, is what
// refuses RankedMeld over a node that has none.
//
// What the dedicated classes do that this does not is read their own representation: the randomized heap
// reports its height so a test can see the coin's balance. A composed heap exposes its shape instead, by
// the same internal reader every one of them uses.
/// <summary>A mergeable heap over a static priority order, built from one merge and one choice.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TNode">The node the tree is made of.</typeparam>
/// <typeparam name="TChoice">Which child each merge descends into, and what it repairs.</typeparam>
public sealed class MeldableHeap<Element, TOrder, TNode, TChoice>
    : IMeldablePriorityQueue<Element, TOrder, MeldableHeap<Element, TOrder, TNode, TChoice>>
    where TOrder : struct, IHeapOrder<Element>
    where TNode : class, IMeldNode<TNode, Element>
    where TChoice : struct, IMeldChoice<TNode>
{
    // The nodes passed on the way down, lent to every merge so that none of them allocates.
    private readonly List<(TNode Node, bool Right)> _path = [];

    private TChoice _choice;
    private TNode? _root;

    /// <summary>Creates an empty heap whose choice is its own default.</summary>
    public MeldableHeap()
    {
    }

    /// <summary>Creates an empty heap from a choice, for one that starts from a state of its own.</summary>
    /// <param name="choice">The choice, such as a coin seeded by the caller.</param>
    public MeldableHeap(TChoice choice) => _choice = choice;

    /// <summary>The number of elements in the heap.</summary>
    public int Count { get; private set; }

    /// <summary>Adds an element by merging a node holding it into the heap.</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item)
    {
        _root = Merge(_root, TNode.Of(item));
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

    /// <summary>Removes the highest-priority element by merging the root's two children.</summary>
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
    public void Meld(MeldableHeap<Element, TOrder, TNode, TChoice> other)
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

    // The tree as text, so that a test can say this heap has the shape its dedicated class builds.
    internal string Shape() => HeapShape.Of(_root, node => (node.Left, node.Right, (object?)node.Value));

    private TNode? Merge(TNode? left, TNode? right) =>
        TreeMeld.Merge<TNode, Element, TOrder, TChoice>(left, right, ref _choice, _path);
}
