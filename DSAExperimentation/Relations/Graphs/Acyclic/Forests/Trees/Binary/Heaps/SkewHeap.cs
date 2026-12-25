using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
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
    private MeldedTree<Element, MeldNode<Element>, SwappingMeld> _tree = new(default);

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _tree.Count;

    /// <summary>Adds an element, amortized O(log n).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item) => _tree.Push(item);

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item) => _tree.TryPeek(out item);

    /// <summary>Removes the highest-priority element, amortized O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item) => _tree.TryPop(out item);

    /// <inheritdoc/>
    public void Meld(SkewHeap<Element, TOrder> other)
    {
        QueueWorkspace.RequireAnother(this, other);
        _tree.TakeFrom(ref other._tree);
    }

    // The tree as text, so that a heap composed from the shared merge can be said to build the same one.
    internal string Shape() => HeapShape.Of(_tree.Root);

    // The higher-priority root stands above; its right spine merges with the other heap, and the
    // children swap unconditionally - the swap, not a stored rank, is the balance. Only the average
    // merge is short: one may walk a spine as long as the heap is large, so the walk goes down the
    // spine in a loop and hangs each root where the swap would have put it, on the left of the last one.
    private readonly struct SwappingMeld : ITreeMeld<MeldNode<Element>, Element>
    {
        public static MeldNode<Element> NodeOf(Element value) => new(value);

        public static Element ValueOf(MeldNode<Element> node) => node.Value;

        public MeldNode<Element>? Merge(MeldNode<Element>? first, MeldNode<Element>? second)
        {
            MeldNode<Element>? root = null;
            MeldNode<Element>? last = null;

            while (first is not null && second is not null)
            {
                if (TOrder.HasPriority(second.Value, first.Value))
                {
                    (first, second) = (second, first);
                }

                Hang(first);
                last = first;
                first = last.Right;
                last.Right = last.Left;
            }

            Hang(first ?? second);
            return root;

            void Hang(MeldNode<Element>? node)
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

        public MeldNode<Element>? WithoutRoot(MeldNode<Element> root) => Merge(root.Left, root.Right);
    }
}
