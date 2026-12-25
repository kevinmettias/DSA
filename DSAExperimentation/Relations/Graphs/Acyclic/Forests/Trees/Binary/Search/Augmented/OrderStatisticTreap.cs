using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The review's search-tree family (the architecture review of 2026-12-04) lists the order-statistic
// tree beside the treap: the same search tree, augmented with each subtree's size, answering
// "which value is the k-th smallest" and "how many values precede this one". It is the treap's
// priority balancing plus an Overlay-free augmentation whose only extra work is refreshing the two
// nodes a rotation rewires - the augmentation the review treats as a cross-family technique.
//
// Priorities are drawn from a caller-supplied Random (§17.6c). The links are Treap's, over nodes that keep
// a size, which every step that moves a node refreshes.
/// <summary>A search tree with random priorities and subtree sizes, answering rank and selection queries.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class OrderStatisticTreap<TValue> : IOrderStatisticSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private readonly PriorityLinks<SizedNode, TValue, SizeKept> _links;
    private SizedNode? _root;

    /// <summary>Creates an empty tree ordered by the value's own comparison, drawing priorities from a stream.</summary>
    /// <param name="random">The stream node priorities are drawn from.</param>
    public OrderStatisticTreap(Random random)
        : this(Comparer<TValue>.Default, random)
    {
    }

    /// <summary>Creates an empty tree ordered by a comparer, drawing priorities from a stream.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    /// <param name="random">The stream node priorities are drawn from.</param>
    public OrderStatisticTreap(IComparer<TValue> comparer, Random random)
    {
        _comparer = comparer;
        _links = new(comparer, random);
    }

    /// <summary>The number of values in the tree.</summary>
    public int Count => SizeKept.CountOf(_root);

    /// <summary>Adds a value, unless the tree already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value) => _root = _links.Inserted(_root, value, out _);

    /// <summary>Tells whether the tree holds a value its comparer finds equal.</summary>
    /// <param name="value">The value to look for.</param>
    /// <returns>true when it is present; false otherwise.</returns>
    public bool Has(TValue value) => SearchTreeDescent.Find(_root, value, _comparer) is not null;

    /// <summary>Removes a value the comparer finds equal, keeping the sizes exact.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>true when a value was removed; false when the tree held none.</returns>
    public bool TryDelete(TValue value)
    {
        _root = _links.Removed(_root, value, out var removed);
        return removed;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => SearchTreeExtremes.TryLeast(_root, out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => SearchTreeExtremes.TryGreatest(_root, out value);

    /// <inheritdoc/>
    public TValue Select(int rank)
    {
        if ((uint)rank >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rank), rank, OrderStatisticConstants.RankMessage);
        }

        return SearchTreeDescent.AtRank<SizedNode, TValue, SizeKept>(_root, rank).Value;
    }

    /// <inheritdoc/>
    public int RankOf(TValue value) => SearchTreeDescent.RankOf<SizedNode, TValue, IComparer<TValue>, SizeKept>(_root, value, _comparer);

    private sealed class SizedNode(TValue value) : PriorityNode<SizedNode, TValue>(value)
    {
        public int Size { get; set; } = 1;
    }

    private readonly struct SizeKept : ISearchNodeKind<SizedNode, TValue>, ISubtreeCount<SizedNode>
    {
        public static SizedNode Leaf(TValue value) => new(value);

        public static void Refresh(SizedNode node) => node.Size = 1 + CountOf(node.Left) + CountOf(node.Right);

        public static int CountOf(SizedNode? subtree) => subtree?.Size ?? 0;
    }
}
