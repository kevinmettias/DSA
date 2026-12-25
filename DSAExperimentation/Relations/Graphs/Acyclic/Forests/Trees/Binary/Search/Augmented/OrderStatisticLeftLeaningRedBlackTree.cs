using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The left-leaning red-black tree augmented with each subtree's size (program S; the ARCHITECTURE 21.10
// search-tree matrix): the same left-leaning insertion as LeftLeaningRedBlackTree plus the standard
// top-down colour flips and deletions, with every rotation and colour flip refreshing the two nodes it
// rewires. Its ranks and selections read the left subtree's size at each descent, and deletion keeps
// the node count exact.
/// <summary>A comparer-ordered red-black search tree with subtree sizes, answering rank and selection queries.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class OrderStatisticLeftLeaningRedBlackTree<TValue> : IOrderStatisticSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private RedBlackNode? _root;

    /// <summary>Creates an empty tree ordered by the value's own comparison.</summary>
    public OrderStatisticLeftLeaningRedBlackTree()
        : this(Comparer<TValue>.Default)
    {
    }

    /// <summary>Creates an empty tree ordered by a comparer.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    public OrderStatisticLeftLeaningRedBlackTree(IComparer<TValue> comparer) => _comparer = comparer;

    /// <inheritdoc/>
    public int Count => SizeOf(_root);

    /// <inheritdoc/>
    public void Insert(TValue value)
    {
        _root = Insert(_root, value, out _);

        if (_root is not null)
        {
            _root.IsRed = false;
        }
    }

    /// <inheritdoc/>
    public bool Has(TValue value)
    {
        var node = _root;

        while (node is not null)
        {
            var order = _comparer.Compare(value, node.Value);

            if (order == 0)
            {
                return true;
            }

            node = order < 0 ? node.Left : node.Right;
        }

        return false;
    }

    /// <inheritdoc/>
    public bool TryDelete(TValue value)
    {
        if (_root is null || !Has(value))
        {
            return false;
        }

        if (!IsRed(_root.Left) && !IsRed(_root.Right))
        {
            _root.IsRed = true;
        }

        _root = Delete(_root, value);

        if (_root is not null)
        {
            _root.IsRed = false;
        }

        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value)
    {
        var node = SearchTreeExtremes.Leftmost(_root);

        if (node is null)
        {
            value = default!;
            return false;
        }

        value = node.Value;
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value)
    {
        var node = SearchTreeExtremes.Rightmost(_root);

        if (node is null)
        {
            value = default!;
            return false;
        }

        value = node.Value;
        return true;
    }

    /// <inheritdoc/>
    public TValue Select(int rank)
    {
        if ((uint)rank >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(nameof(rank), rank, "The rank must be below the value count.");
        }

        var node = _root!;

        while (true)
        {
            var leftSize = SizeOf(node.Left);

            if (rank < leftSize)
            {
                node = node.Left!;
            }
            else if (rank == leftSize)
            {
                return node.Value;
            }
            else
            {
                rank -= leftSize + 1;
                node = node.Right!;
            }
        }
    }

    /// <inheritdoc/>
    public int RankOf(TValue value)
    {
        var rank = 0;
        var node = _root;

        while (node is not null)
        {
            if (_comparer.Compare(value, node.Value) <= 0)
            {
                node = node.Left;
                continue;
            }

            rank += SizeOf(node.Left) + 1;
            node = node.Right;
        }

        return rank;
    }

    private RedBlackNode Insert(RedBlackNode? node, TValue value, out bool added)
    {
        if (node is null)
        {
            added = true;
            return new RedBlackNode(value) { IsRed = true };
        }

        var order = _comparer.Compare(value, node.Value);

        if (order == 0)
        {
            added = false;
            return node;
        }

        if (order < 0)
        {
            node.Left = Insert(node.Left, value, out added);
        }
        else
        {
            node.Right = Insert(node.Right, value, out added);
        }

        return added ? FixUp(node) : node;
    }

    private RedBlackNode? Delete(RedBlackNode? node, TValue value)
    {
        if (node is null)
        {
            return null;
        }

        var order = _comparer.Compare(value, node.Value);

        if (order < 0)
        {
            if (!IsRed(node.Left) && !IsRed(node.Left?.Left))
            {
                node = MoveRedLeft(node);
            }

            node.Left = Delete(node.Left, value);
        }
        else
        {
            if (IsRed(node.Left))
            {
                node = RotateRight(node);
            }

            if (_comparer.Compare(value, node.Value) == 0 && node.Right is null)
            {
                return null;
            }

            if (!IsRed(node.Right) && !IsRed(node.Right?.Left))
            {
                node = MoveRedRight(node);
            }

            if (_comparer.Compare(value, node.Value) == 0)
            {
                node.Value = SearchTreeExtremes.Leftmost(node.Right!)!.Value;
                node.Right = DeleteMin(node.Right!);
            }
            else
            {
                node.Right = Delete(node.Right, value);
            }
        }

        return FixUp(node);
    }

    private RedBlackNode? DeleteMin(RedBlackNode node)
    {
        if (node.Left is null)
        {
            return null;
        }

        if (!IsRed(node.Left) && !IsRed(node.Left.Left))
        {
            node = MoveRedLeft(node);
        }

        node.Left = DeleteMin(node.Left!);
        return FixUp(node);
    }

    private RedBlackNode FixUp(RedBlackNode node)
    {
        if (IsRed(node.Right) && !IsRed(node.Left))
        {
            node = RotateLeft(node);
        }

        if (IsRed(node.Left) && IsRed(node.Left!.Left))
        {
            node = RotateRight(node);
        }

        if (IsRed(node.Left) && IsRed(node.Right))
        {
            FlipColors(node);
        }

        Refresh(node);
        return node;
    }

    private RedBlackNode MoveRedLeft(RedBlackNode node)
    {
        FlipColors(node);

        if (IsRed(node.Right!.Left))
        {
            node.Right = RotateRight(node.Right);
            node = RotateLeft(node);
            FlipColors(node);
        }

        Refresh(node);
        return node;
    }

    private RedBlackNode MoveRedRight(RedBlackNode node)
    {
        FlipColors(node);

        if (IsRed(node.Left?.Left))
        {
            node = RotateRight(node);
            FlipColors(node);
        }

        Refresh(node);
        return node;
    }

    private RedBlackNode RotateLeft(RedBlackNode node)
    {
        var pivot = node.Right!;
        node.Right = pivot.Left;
        pivot.Left = node;
        pivot.IsRed = node.IsRed;
        node.IsRed = true;
        Refresh(node);
        Refresh(pivot);
        return pivot;
    }

    private RedBlackNode RotateRight(RedBlackNode node)
    {
        var pivot = node.Left!;
        node.Left = pivot.Right;
        pivot.Right = node;
        pivot.IsRed = node.IsRed;
        node.IsRed = true;
        Refresh(node);
        Refresh(pivot);
        return pivot;
    }

    private static void FlipColors(RedBlackNode node)
    {
        node.IsRed = !node.IsRed;
        node.Left!.IsRed = !node.Left.IsRed;
        node.Right!.IsRed = !node.Right.IsRed;
    }

    private static void Refresh(RedBlackNode node) =>
        node.Size = 1 + SizeOf(node.Left) + SizeOf(node.Right);

    private static bool IsRed(RedBlackNode? node) => node is { IsRed: true };

    private static int SizeOf(RedBlackNode? node) => node?.Size ?? 0;

    private sealed class RedBlackNode(TValue value) : IBinaryChildLinks<RedBlackNode>
    {
        public TValue Value { get; set; } = value;

        public bool IsRed { get; set; }

        public int Size { get; set; } = 1;

        public RedBlackNode? Left { get; set; }

        public RedBlackNode? Right { get; set; }
    }
}
