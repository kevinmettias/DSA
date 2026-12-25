using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The review's search-tree family (the architecture review of 2026-12-04): a treap is the plain BST
// with a priority per node and the heap order on priorities, and it is the first configuration to
// reuse BinaryTreeRotations rather than rewrite them - the reuse the review's "a shared rotation
// primitive may be the correct level of reuse" predicts.
//
// A node's priority is drawn from a caller-supplied Random when it is inserted, never from a hidden
// generator (§17.6c), so a test replays a seed and a simulation keeps its stream. The priorities make
// the expected height O(log n) for any insertion order; like BinarySearchTree, nothing enforces the
// bound, and an adversarial priority stream could degrade it, which is the caller's precondition.
//
// Insert keeps the BST order by comparing and the heap order by rotating a child above its parent
// when its priority is smaller; delete merges the two subtrees by priority. Both are recursive - a
// tree of the expected height is shallow enough, as BinarySearchTree's own comment states for its
// delete - and the rotations are the shared primitive's.
/// <summary>A search tree ordered by a comparer and kept balanced by random priorities, via shared rotations.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class Treap<TValue> : IRemovableOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private readonly Random _random;
    private TreapNode? _root;
    private int _count;

    /// <summary>Creates an empty treap ordered by the value's own comparison, drawing priorities from a stream.</summary>
    /// <param name="random">The stream node priorities are drawn from.</param>
    public Treap(Random random)
        : this(Comparer<TValue>.Default, random)
    {
    }

    /// <summary>Creates an empty treap ordered by a comparer, drawing priorities from a stream.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    /// <param name="random">The stream node priorities are drawn from.</param>
    public Treap(IComparer<TValue> comparer, Random random)
    {
        _comparer = comparer;
        _random = random;
    }

    /// <summary>The number of values in the treap.</summary>
    public int Count => _count;

    /// <summary>Adds a value, unless the treap already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value)
    {
        _root = Insert(_root, value, out var added);

        if (added)
        {
            _count++;
        }
    }

    /// <summary>Tells whether the treap holds a value its comparer finds equal.</summary>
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

    /// <summary>Removes a value the comparer finds equal, keeping the remaining order and heap.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>true when a value was removed; false when the treap held none.</returns>
    public bool TryDelete(TValue value)
    {
        _root = Delete(_root, value, out var removed);

        if (removed)
        {
            _count--;
        }

        return removed;
    }

    // The BST insert, then the one rotation that restores the heap order when the new child outranks
    // its parent - the subtree the rotation returns is the new root of this position.
    private TreapNode Insert(TreapNode? node, TValue value, out bool added)
    {
        if (node is null)
        {
            added = true;
            return new TreapNode(value, _random.Next());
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

            if (added && node.Left!.Priority < node.Priority)
            {
                return BinaryTreeRotations.RotateRight(node);
            }
        }
        else
        {
            node.Right = Insert(node.Right, value, out added);

            if (added && node.Right!.Priority < node.Priority)
            {
                return BinaryTreeRotations.RotateLeft(node);
            }
        }

        return node;
    }

    private TreapNode? Delete(TreapNode? node, TValue value, out bool removed)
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
            return node;
        }

        if (order > 0)
        {
            node.Right = Delete(node.Right, value, out removed);
            return node;
        }

        removed = true;
        return Merge(node.Left, node.Right);
    }

    // Joins two subtrees whose every left value precedes every right value, keeping the heap order:
    // the smaller-priority root stands above and the other subtree merges into the side it belongs.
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
            return left;
        }

        right.Left = Merge(left, right.Left);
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

        public TreapNode? Left { get; set; }

        public TreapNode? Right { get; set; }
    }
}
