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
// The steps are PriorityLinks', which the treaps that also keep a size or a largest end share. They are
// recursive: a tree of the expected height is shallow enough.
/// <summary>A search tree ordered by a comparer and kept balanced by random priorities, via shared rotations.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class Treap<TValue> : IRemovableOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private readonly PriorityLinks<PlainNode, TValue, NothingKept> _links;
    private PlainNode? _root;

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
        _links = new(comparer, random);
    }

    /// <summary>The number of values in the treap.</summary>
    public int Count { get; private set; }

    /// <summary>The root's height, one for a single node and zero for an empty treap.</summary>
    public int Height => SearchTreeExtremes.HeightOf(_root);

    /// <summary>Adds a value, unless the treap already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value)
    {
        _root = _links.Inserted(_root, value, out var added);
        Count += added ? 1 : 0;
    }

    /// <summary>Tells whether the treap holds a value its comparer finds equal.</summary>
    /// <param name="value">The value to look for.</param>
    /// <returns>true when it is present; false otherwise.</returns>
    public bool Has(TValue value) => SearchTreeDescent.Find(_root, value, _comparer) is not null;

    /// <summary>Removes a value the comparer finds equal, keeping the remaining order and heap.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>true when a value was removed; false when the treap held none.</returns>
    public bool TryDelete(TValue value)
    {
        _root = _links.Removed(_root, value, out var removed);
        Count -= removed ? 1 : 0;
        return removed;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => SearchTreeExtremes.TryLeast(_root, out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => SearchTreeExtremes.TryGreatest(_root, out value);

    private sealed class PlainNode(TValue value) : PriorityNode<PlainNode, TValue>(value);

    private readonly struct NothingKept : ISearchNodeKind<PlainNode, TValue>
    {
        public static PlainNode Leaf(TValue value) => new(value);

        public static void Refresh(PlainNode node)
        {
        }
    }
}
