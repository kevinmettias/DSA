using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;

// The review's heaps row (the architecture review of 2026-12-04) lists mergeable configurations among
// a priority queue's choices. The leftist heap is the one whose merge is its primitive: every node
// keeps a null-path length (its rank), a merge recurses down the right spine and swaps children so the
// left spine is never shorter, and insert, pop and meld all read as one merge. It is the linked,
// persistent-friendly complement to Heap and DaryHeap's array layout. Its merge is what is its own; the
// queue around it is MeldedTree's.
//
// The ordering is the same static TOrder argument the array heaps take, so min and max configurations
// are the same type with a different argument, and no runtime comparer object exists.
/// <summary>A mergeable heap over a static priority order, merging in O(log n) by null-path ranks.</summary>
/// <typeparam name="Element">The element type stored in the heap.</typeparam>
/// <typeparam name="TOrder">The static priority ordering: minimum-first or maximum-first.</typeparam>
public sealed class LeftistHeap<Element, TOrder> : IMeldablePriorityQueue<Element, TOrder, LeftistHeap<Element, TOrder>>
    where TOrder : struct, IHeapOrder<Element>
{
    private MeldedTree<Element, RankedMeldNode<Element>, RightSpineMeld> _tree = new(default);

    /// <summary>The number of elements in the heap.</summary>
    public int Count => _tree.Count;

    /// <summary>Adds an element in O(log n).</summary>
    /// <param name="item">The element to add.</param>
    public void Push(Element item) => _tree.Push(item);

    /// <summary>Reads the highest-priority element without removing it.</summary>
    /// <param name="item">The highest-priority element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when the heap holds an element; false when it is empty.</returns>
    public bool TryPeek(out Element item) => _tree.TryPeek(out item);

    /// <summary>Removes the highest-priority element in O(log n).</summary>
    /// <param name="item">The removed element, or <c>default</c> when the heap is empty.</param>
    /// <returns>true when an element was removed; false when the heap is empty.</returns>
    public bool TryPop(out Element item) => _tree.TryPop(out item);

    /// <inheritdoc/>
    public void Meld(LeftistHeap<Element, TOrder> other)
    {
        QueueWorkspace.RequireAnother(this, other);
        _tree.TakeFrom(ref other._tree);
    }

    // The tree as text, so that a heap composed from the shared merge can be said to build the same one.
    internal string Shape() => HeapShape.Of(_tree.Root);

    // The higher-priority root stands above, its right spine merges with the other heap, and RankedMeld then
    // keeps the left child's rank from being the smaller, so the recursion is as short as the right spine.
    private readonly struct RightSpineMeld : ITreeMeld<RankedMeldNode<Element>, Element>
    {
        public static RankedMeldNode<Element> NodeOf(Element value) => new(value);

        public static Element ValueOf(RankedMeldNode<Element> node) => node.Value;

        public RankedMeldNode<Element>? Merge(RankedMeldNode<Element>? first, RankedMeldNode<Element>? second)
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

            first.Right = Merge(first.Right, second);
            default(RankedMeld<Element>).Repair(first);
            return first;
        }

        public RankedMeldNode<Element>? WithoutRoot(RankedMeldNode<Element> root) => Merge(root.Left, root.Right);
    }
}
