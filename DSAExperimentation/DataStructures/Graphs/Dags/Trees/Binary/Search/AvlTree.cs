using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

// The review's search-tree family (the architecture review of 2026-12-04): the AVL configuration adds
// one height per node and rebalances with the shared rotations, the deterministic counterpart of the
// treap's random priorities. A node's height is its longest downward path; every insert and delete
// refreshes the heights it touched and rotates where the two child heights differ by more than one,
// the double rotation when the inner grandchild is the taller one.
//
// Unlike the treap the balance is guaranteed rather than expected: no input order can make an AVL
// tree taller than about 1.44 log2(n), which the tests check on sorted input - the case a plain BST
// degrades to a path on.
//
// Rotations rewrite links only, so the nodes each rotation rewires have their heights refreshed
// immediately after - the demoted node before the promoted one - the same augmentation discipline
// P2.43 states for sizes.
//
// The order is a dimension of its own (program S, S12): this tree is AvlTree<TValue, TComparer> with the
// order bound to RuntimeComparer, a comparer object consulted through an interface call per comparison,
// as it always was. The two-argument tree takes the order as a struct comparer type argument, so a static
// order - NaturalOrderComparer, the value's own CompareTo - gets its own instantiation with the comparison
// inlined, while balance, node layout and the rotations stay one implementation.
/// <summary>A comparer-ordered search tree kept balanced by heights and the shared rotations.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class AvlTree<TValue> : IRemovableOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly AvlTree<TValue, RuntimeComparer<TValue>> _tree;

    /// <summary>Creates an empty tree ordered by the value's own comparison.</summary>
    public AvlTree()
        : this(Comparer<TValue>.Default)
    {
    }

    /// <summary>Creates an empty tree ordered by a comparer.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    public AvlTree(IComparer<TValue> comparer) => _tree = new(new RuntimeComparer<TValue>(comparer));

    /// <summary>The number of values in the tree.</summary>
    public int Count => _tree.Count;

    /// <summary>The root's height, one for a single node and zero for an empty tree.</summary>
    public int Height => _tree.Height;

    /// <summary>Adds a value, unless the tree already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value) => _tree.Insert(value);

    /// <summary>Tells whether the tree holds a value its comparer finds equal.</summary>
    /// <param name="value">The value to look for.</param>
    /// <returns>true when it is present; false otherwise.</returns>
    public bool Has(TValue value) => _tree.Has(value);

    /// <summary>Removes a value the comparer finds equal, keeping the heights balanced.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>true when a value was removed; false when the tree held none.</returns>
    public bool TryDelete(TValue value) => _tree.TryDelete(value);

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => _tree.TryGetMinimum(out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => _tree.TryGetMaximum(out value);
}

/// <summary>An AVL tree whose order is a struct comparer type argument, so a static order compiles inline.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TComparer">The order, a struct comparer: NaturalOrderComparer, RuntimeComparer or any other.</typeparam>
public sealed class AvlTree<TValue, TComparer> : IRemovableOrderedSet<TValue>
    where TComparer : struct, IComparer<TValue>
{
    private readonly TComparer _comparer;
    private AvlNode? _root;
    private int _count;

    /// <summary>Creates an empty tree ordered by a comparer.</summary>
    /// <param name="comparer">The order the search tree keeps; a static order's default value.</param>
    public AvlTree(TComparer comparer) => _comparer = comparer;

    /// <summary>The number of values in the tree.</summary>
    public int Count => _count;

    /// <summary>The root's height, one for a single node and zero for an empty tree.</summary>
    public int Height => HeightOf(_root);

    /// <summary>Adds a value, unless the tree already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value)
    {
        _root = Insert(_root, value, out var added);

        if (added)
        {
            _count++;
        }
    }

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

    /// <summary>Removes a value the comparer finds equal, keeping the heights balanced.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>true when a value was removed; false when the tree held none.</returns>
    public bool TryDelete(TValue value)
    {
        _root = Delete(_root, value, out var removed);

        if (removed)
        {
            _count--;
        }

        return removed;
    }

    private static int HeightOf(AvlNode? node) => node?.Height ?? 0;

    private static void Refresh(AvlNode node) => node.Height = 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    private static int BalanceOf(AvlNode node) => HeightOf(node.Left) - HeightOf(node.Right);

    private AvlNode Insert(AvlNode? node, TValue value, out bool added)
    {
        if (node is null)
        {
            added = true;
            return new AvlNode(value);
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

        Refresh(node);
        return Rebalance(node);
    }

    private AvlNode? Delete(AvlNode? node, TValue value, out bool removed)
    {
        if (node is null)
        {
            removed = false;
            return null;
        }

        var order = _comparer.Compare(value, node.Value);

        if (order < 0)
        {
            node.Left = Delete(node.Left, value, out removed);
        }
        else if (order > 0)
        {
            node.Right = Delete(node.Right, value, out removed);
        }
        else
        {
            removed = true;

            if (node.Left is null)
            {
                return node.Right;
            }

            if (node.Right is null)
            {
                return node.Left;
            }

            var (successor, remaining) = RemoveMin(node.Right);
            node.Value = successor;
            node.Right = remaining;
        }

        Refresh(node);
        return Rebalance(node);
    }

    // Removes the smallest node of a subtree and hands its value back with the subtree that remains;
    // the nodes on the way up are rebalanced like any delete's.
    private (TValue Value, AvlNode? Remaining) RemoveMin(AvlNode node)
    {
        if (node.Left is null)
        {
            return (node.Value, node.Right);
        }

        var (value, remaining) = RemoveMin(node.Left);
        node.Left = remaining;
        Refresh(node);
        return (value, Rebalance(node));
    }

    private static AvlNode Rebalance(AvlNode node)
    {
        var balance = BalanceOf(node);

        if (balance > 1 && node.Left is { } left)
        {
            if (BalanceOf(left) < 0)
            {
                var inner = BinaryTreeRotations.RotateLeft(left);
                node.Left = inner;
                Refresh(left);
                Refresh(inner);
            }

            var pivot = BinaryTreeRotations.RotateRight(node);
            Refresh(node);
            Refresh(pivot);
            return pivot;
        }

        if (balance < -1 && node.Right is { } right)
        {
            if (BalanceOf(right) > 0)
            {
                var inner = BinaryTreeRotations.RotateRight(right);
                node.Right = inner;
                Refresh(right);
                Refresh(inner);
            }

            var pivot = BinaryTreeRotations.RotateLeft(node);
            Refresh(node);
            Refresh(pivot);
            return pivot;
        }

        return node;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value)
    {
        var node = SearchTreeExtremes.Leftmost(_root);

        // presumption: allow -- value is only meaningful when this returns true, the TryGet contract.
        value = node is null ? default! : node.Value;
        return node is not null;
    }

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value)
    {
        var node = SearchTreeExtremes.Rightmost(_root);

        // presumption: allow -- value is only meaningful when this returns true, the TryGet contract.
        value = node is null ? default! : node.Value;
        return node is not null;
    }

    private sealed class AvlNode(TValue value) : IBinaryChildLinks<AvlNode>
    {
        public TValue Value { get; set; } = value;

        public int Height { get; set; } = 1;

        public AvlNode? Left { get; set; }

        public AvlNode? Right { get; set; }
    }
}
