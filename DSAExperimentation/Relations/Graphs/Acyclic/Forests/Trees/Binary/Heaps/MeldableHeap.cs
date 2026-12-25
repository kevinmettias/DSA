using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// A meldable priority queue that is nothing but a merge and a choice (Program Y, proof D). The queue is MeldedTree's and the
// merge is TreeMeld's, and composed with RankedMeld, SwappedMeld or CoinMeld it is a leftist, a skew or a randomized heap.
// LeftistHeap, SkewHeap and RandomizedMeldableHeap each write that one merge by hand for speed, and the tests check that
// they build the same tree.
//
// The node type is a parameter, because the rank is a node's business: a skew heap is composed over MeldNode and stores no
// rank, and the compiler, not a comment, is what refuses RankedMeld over a node that has none.
/// <summary>A mergeable heap over a static priority order, built from one merge and one choice.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
/// <typeparam name="TNode">The node the tree is made of.</typeparam>
/// <typeparam name="TChoice">Which child each merge descends into, and what it repairs.</typeparam>
public sealed class MeldableHeap<Element, TOrder, TNode, TChoice>
    : IMeldablePriorityQueue<Element, TOrder, MeldableHeap<Element, TOrder, TNode, TChoice>>
    where TOrder : struct, IHeapOrder<Element>
    where TNode : BinaryNode<TNode, Element>
    where TChoice : struct, IMeldChoice<TNode, Element>
{
    private MeldedTree<Element, TNode, ChosenMeld> _tree;

    /// <summary>Creates an empty heap whose choice is its own default.</summary>
    public MeldableHeap()
        : this(default)
    {
    }

    /// <summary>Creates an empty heap from a choice, for one that starts from a state of its own.</summary>
    /// <param name="choice">The choice, such as a coin seeded by the caller.</param>
    public MeldableHeap(TChoice choice) => _tree = new(new(choice));

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _tree.Count;

    /// <summary>Adds an element by merging a node holding it into the heap.</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item) => _tree.Push(item);

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item) => _tree.TryPeek(out item);

    /// <summary>Removes the highest-priority element by merging the root's two children.</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item) => _tree.TryPop(out item);

    /// <inheritdoc/>
    public void Meld(MeldableHeap<Element, TOrder, TNode, TChoice> other)
    {
        QueueWorkspace.RequireAnother(this, other);
        _tree.TakeFrom(ref other._tree);
    }

    // The tree as text, so that a test can say this heap has the shape its dedicated class builds.
    internal string Shape() => HeapShape.Of(_tree.Root);

    private struct ChosenMeld(TChoice choice) : ITreeMeld<TNode, Element>
    {
        // The nodes passed on the way down, lent to every merge so that none of them allocates.
        private readonly List<(TNode Node, bool Right)> _path = [];
        private TChoice _choice = choice;

        public static TNode NodeOf(Element value) => TChoice.NodeOf(value);

        public static Element ValueOf(TNode node) => node.Value;

        public TNode? Merge(TNode? first, TNode? second) =>
            TreeMeld.Merge<TNode, Element, TOrder, TChoice>(first, second, ref _choice, _path);

        public TNode? WithoutRoot(TNode root) => Merge(root.Left, root.Right);
    }
}
