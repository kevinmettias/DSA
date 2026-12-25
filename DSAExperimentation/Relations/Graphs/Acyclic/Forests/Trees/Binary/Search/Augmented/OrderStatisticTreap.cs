using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The review's search-tree family (the architecture review of 2026-12-04) lists the order-statistic
// tree beside the treap: the same search tree, augmented with each subtree's size, answering
// "which value is the k-th smallest" and "how many values precede this one". It is the treap's
// priority balancing plus an Overlay-free augmentation whose only extra work is refreshing the two
// nodes a rotation rewires - the augmentation the review treats as a cross-family technique.
//
// Priorities are drawn from a caller-supplied Random (§17.6c). The sizes are exact under the shared
// rotations because every insert, delete and merge refreshes the nodes it touches, and a rotation's
// two nodes are refreshed together immediately after.
/// <summary>A search tree with random priorities and subtree sizes, answering rank and selection queries.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class OrderStatisticTreap<TValue> : IOrderStatisticSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private readonly Random _random;
    private TreapNode? _root;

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
        _random = random;
    }

    /// <summary>The number of values in the tree.</summary>
    public int Count => SizeOf(_root);

    /// <summary>Adds a value, unless the tree already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value) => _root = Insert(_root, value);

    /// <summary>Tells whether the tree holds a value its comparer finds equal.</summary>
    /// <param name="value">The value to look for.</param>
    /// <returns>true when it is present; false otherwise.</returns>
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

    /// <summary>Removes a value the comparer finds equal, keeping the sizes exact.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>true when a value was removed; false when the tree held none.</returns>
    public bool TryDelete(TValue value)
    {
        var before = Count;
        _root = Delete(_root, value);
        return Count != before;
    }

    /// <summary>Finds the value of a given rank in the tree's order.</summary>
    /// <param name="rank">The rank, from 0 for the smallest value below <see cref="Count"/>.</param>
    /// <returns>The value of that rank.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rank"/> is below 0 or not below <see cref="Count"/>.</exception>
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

    /// <summary>Counts the stored values the comparer places before a value.</summary>
    /// <param name="value">The value to rank.</param>
    /// <returns>How many stored values compare below it; 0 when none do.</returns>
    public int RankOf(TValue value)
    {
        var rank = 0;
        var node = _root;

        while (node is not null)
        {
            var order = _comparer.Compare(value, node.Value);

            if (order <= 0)
            {
                node = node.Left;
                continue;
            }

            rank += SizeOf(node.Left) + 1;
            node = node.Right;
        }

        return rank;
    }

    private static int SizeOf(TreapNode? node) => node?.Size ?? 0;

    private void Refresh(TreapNode node) => node.Size = 1 + SizeOf(node.Left) + SizeOf(node.Right);

    private TreapNode Insert(TreapNode? node, TValue value)
    {
        if (node is null)
        {
            return new TreapNode(value, _random.Next());
        }

        var order = _comparer.Compare(value, node.Value);

        if (order == 0)
        {
            return node;
        }

        if (order < 0)
        {
            node.Left = Insert(node.Left, value);

            if (node.Left.Priority < node.Priority)
            {
                var pivot = BinaryTreeRotations.RotateRight(node);
                Refresh(node);
                Refresh(pivot);
                return pivot;
            }
        }
        else
        {
            node.Right = Insert(node.Right, value);

            if (node.Right.Priority < node.Priority)
            {
                var pivot = BinaryTreeRotations.RotateLeft(node);
                Refresh(node);
                Refresh(pivot);
                return pivot;
            }
        }

        Refresh(node);
        return node;
    }

    private TreapNode? Delete(TreapNode? node, TValue value)
    {
        if (node is null)
        {
            return null;
        }

        var order = _comparer.Compare(value, node.Value);

        if (order < 0)
        {
            node.Left = Delete(node.Left, value);
        }
        else if (order > 0)
        {
            node.Right = Delete(node.Right, value);
        }
        else
        {
            return Merge(node.Left, node.Right);
        }

        Refresh(node);
        return node;
    }

    private static TreapNode? Merge(TreapNode? left, TreapNode? right)
    {
        if (left is null)
        {
            return right;
        }

        if (right is null)
        {
            return left;
        }

        if (left.Priority < right.Priority)
        {
            left.Right = Merge(left.Right, right);
            left.Size = 1 + SizeOf(left.Left) + SizeOf(left.Right);
            return left;
        }

        right.Left = Merge(left, right.Left);
        right.Size = 1 + SizeOf(right.Left) + SizeOf(right.Right);
        return right;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value)
    {
        var node = SearchTreeExtremes.Leftmost(_root);

        if (node is null)
        {
            // The TryGet contract: value means nothing when this returns false.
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
            // The TryGet contract: value means nothing when this returns false.
            value = default!;
            return false;
        }

        value = node.Value;
        return true;
    }

    private sealed class TreapNode(TValue value, int priority) : IBinaryChildLinks<TreapNode>
    {
        public TValue Value { get; } = value;

        public int Priority { get; } = priority;

        public int Size { get; set; } = 1;

        public TreapNode? Left { get; set; }

        public TreapNode? Right { get; set; }
    }
}
