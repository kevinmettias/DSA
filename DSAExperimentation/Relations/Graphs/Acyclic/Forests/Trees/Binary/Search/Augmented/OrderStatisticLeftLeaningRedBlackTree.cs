using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The left-leaning red-black tree augmented with each subtree's size (program S; the ARCHITECTURE 21.10
// search-tree matrix): the links of LeftLeaningRedBlackTree over nodes that keep a size, which every
// step that moves a node refreshes. Its ranks and selections read the left subtree's size at each node on
// the way down, and the count is the root's size.
/// <summary>A comparer-ordered red-black search tree with subtree sizes, answering rank and selection queries.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class OrderStatisticLeftLeaningRedBlackTree<TValue> : IOrderStatisticSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private readonly LeftLeaningLinks<SizedNode, TValue, SizeKept> _links;
    private SizedNode? _root;

    /// <summary>Creates an empty tree ordered by the value's own comparison.</summary>
    public OrderStatisticLeftLeaningRedBlackTree()
        : this(Comparer<TValue>.Default)
    {
    }

    /// <summary>Creates an empty tree ordered by a comparer.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    public OrderStatisticLeftLeaningRedBlackTree(IComparer<TValue> comparer)
    {
        _comparer = comparer;
        _links = new(comparer);
    }

    /// <inheritdoc/>
    public int Count => SizeKept.CountOf(_root);

    /// <inheritdoc/>
    public void Insert(TValue value) => _root = _links.Inserted(_root, value, out _);

    /// <inheritdoc/>
    public bool Has(TValue value) => SearchTreeDescent.Find(_root, value, _comparer) is not null;

    /// <inheritdoc/>
    public bool TryDelete(TValue value)
    {
        if (_root is null || !Has(value))
        {
            return false;
        }

        _root = _links.Removed(_root, value);
        return true;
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

    private sealed class SizedNode(TValue value) : ColoredNode<SizedNode, TValue>(value)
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
