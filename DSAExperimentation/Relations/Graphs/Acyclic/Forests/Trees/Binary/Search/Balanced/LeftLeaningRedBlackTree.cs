using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The review's search-tree family (the architecture review of 2026-12-04) lists the red-black tree's
// configuration as a node color. The left-leaning variant is the one that keeps insertion to the
// shared rotations plus color flips: every insert fixes the invariant bottom-up with "lean a right red
// link left", "rotate a left-left red pair", and "split a node with two red children", so no separate
// case analysis is needed and the same BinaryTreeRotations rewires the links.
//
// Insert-only, like the treap: deletion in a red-black tree is the part that needs its own pass, and
// no consumer has needed it. The tree keeps the guarantees an insert-only red-black tree states - BST
// order, no two red links in a row, every root-to-leaf path with the same black height - of which the
// observable consequence is that no insertion order makes the height exceed 2 log2(n + 1), which
// `Height` exposes and the tests check on sorted input.
/// <summary>A comparer-ordered search tree kept balanced by left-leaning red links and the shared rotations.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class LeftLeaningRedBlackTree<TValue> : IOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private RedBlackNode? _root;
    private int _count;

    /// <summary>Creates an empty tree ordered by the value's own comparison.</summary>
    public LeftLeaningRedBlackTree()
        : this(Comparer<TValue>.Default)
    {
    }

    /// <summary>Creates an empty tree ordered by a comparer.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    public LeftLeaningRedBlackTree(IComparer<TValue> comparer) => _comparer = comparer;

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

        _root.IsRed = false;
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

    private static int HeightOf(RedBlackNode? node) =>
        node is null ? 0 : 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    private static bool IsRed(RedBlackNode? node) => node is { IsRed: true };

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

    // The left-leaning invariant restored on the way up: a right red link leans left, a left-left red
    // pair rotates right, and a node with two red children flips its colors. Order matters - the leans
    // come before the split.
    private static RedBlackNode FixUp(RedBlackNode node)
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

        return node;
    }

    private static RedBlackNode RotateLeft(RedBlackNode node)
    {
        var pivot = BinaryTreeRotations.RotateLeft(node);
        pivot.IsRed = node.IsRed;
        node.IsRed = true;
        return pivot;
    }

    private static RedBlackNode RotateRight(RedBlackNode node)
    {
        var pivot = BinaryTreeRotations.RotateRight(node);
        pivot.IsRed = node.IsRed;
        node.IsRed = true;
        return pivot;
    }

    private static void FlipColors(RedBlackNode node)
    {
        node.IsRed = true;
        node.Left!.IsRed = false;
        node.Right!.IsRed = false;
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

    private sealed class RedBlackNode(TValue value) : IBinaryChildLinks<RedBlackNode>
    {
        public TValue Value { get; } = value;

        public bool IsRed { get; set; }

        public RedBlackNode? Left { get; set; }

        public RedBlackNode? Right { get; set; }
    }
}
