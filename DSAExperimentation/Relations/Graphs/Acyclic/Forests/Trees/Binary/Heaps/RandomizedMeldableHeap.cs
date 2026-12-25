using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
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
    private MeldedTree<Element, MeldNode<Element>, CoinChosenMeld> _tree = new(new());

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _tree.Count;

    /// <summary>Adds an element, expected O(log n).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item) => _tree.Push(item);

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item) => _tree.TryPeek(out item);

    /// <summary>Removes the highest-priority element, expected O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item) => _tree.TryPop(out item);

    /// <inheritdoc/>
    public void Meld(RandomizedMeldableHeap<Element, TOrder> other)
    {
        QueueWorkspace.RequireAnother(this, other);
        _tree.TakeFrom(ref other._tree);
    }

    // The number of nodes on the longest path from the root, read without changing anything.
    internal int Height() => HeightOf(_tree.Root);

    private static int HeightOf(MeldNode<Element>? node) => node is null ? 0 : 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    // The tree as text, so that a heap composed from the shared merge can be said to build the same one.
    internal string Shape() => HeapShape.Of(_tree.Root);

    // The higher-priority root stands above, and the other heap merges into the child the coin picks.
    private struct CoinChosenMeld() : ITreeMeld<MeldNode<Element>, Element>
    {
        // The same start for every heap, so a run is reproducible.
        private CoinMeld<Element> _coin = new(CoinMeld<Element>.DefaultSeed);

        public static MeldNode<Element> NodeOf(Element value) => new(value);

        public static Element ValueOf(MeldNode<Element> node) => node.Value;

        public MeldNode<Element>? Merge(MeldNode<Element>? first, MeldNode<Element>? second)
        {
            if (first is null)
            {
                return second;
            }

            if (second is null)
            {
                return first;
            }

            if (TOrder.HasPriority(second.Value, first.Value))
            {
                (first, second) = (second, first);
            }

            if (_coin.DescendsRight())
            {
                first.Right = Merge(first.Right, second);
            }
            else
            {
                first.Left = Merge(first.Left, second);
            }

            return first;
        }

        public MeldNode<Element>? WithoutRoot(MeldNode<Element> root) => Merge(root.Left, root.Right);
    }
}
