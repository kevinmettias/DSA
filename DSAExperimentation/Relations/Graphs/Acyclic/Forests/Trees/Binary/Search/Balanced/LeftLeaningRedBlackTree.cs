using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The review's search-tree family (the architecture review of 2026-12-04) lists the red-black tree's
// configuration as a node color. The left-leaning variant is the one that keeps insertion to the
// shared rotations plus color flips: every insert fixes the invariant bottom-up with "lean a right red
// link left", "rotate a left-left red pair", and "split a node with two red children", so no separate
// case analysis is needed and the same BinaryTreeRotations rewires the links.
//
// The tree keeps the guarantees a red-black tree states - BST order, no two red links in a row, every
// root-to-leaf path with the same black height - of which the observable consequence is that no order of
// insertions and removals makes the height exceed 2 log2(n + 1), which `Height` exposes and the tests
// check on sorted input. The steps are LeftLeaningLinks', which the tree that also keeps sizes shares.
/// <summary>A comparer-ordered search tree kept balanced by left-leaning red links and the shared rotations.</summary>
/// <typeparam name="TValue">The value type, ordered by a comparer.</typeparam>
public sealed class LeftLeaningRedBlackTree<TValue> : IRemovableOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private readonly LeftLeaningLinks<PlainNode, TValue, NothingKept> _links;
    private PlainNode? _root;

    /// <summary>Creates an empty tree ordered by the value's own comparison.</summary>
    public LeftLeaningRedBlackTree()
        : this(Comparer<TValue>.Default)
    {
    }

    /// <summary>Creates an empty tree ordered by a comparer.</summary>
    /// <param name="comparer">The order the search tree keeps.</param>
    public LeftLeaningRedBlackTree(IComparer<TValue> comparer)
    {
        _comparer = comparer;
        _links = new(comparer);
    }

    /// <summary>The number of values in the tree.</summary>
    public int Count { get; private set; }

    /// <summary>The root's height, one for a single node and zero for an empty tree.</summary>
    public int Height => SearchTreeExtremes.HeightOf(_root);

    /// <summary>Adds a value, unless the tree already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value)
    {
        _root = _links.Inserted(_root, value, out var added);
        Count += added ? 1 : 0;
    }

    /// <summary>Tells whether the tree holds a value its comparer finds equal.</summary>
    /// <param name="value">The value to look for.</param>
    /// <returns>true when it is present; false otherwise.</returns>
    public bool Has(TValue value) => SearchTreeDescent.Find(_root, value, _comparer) is not null;

    /// <inheritdoc/>
    public bool TryDelete(TValue value)
    {
        if (_root is null || !Has(value))
        {
            return false;
        }

        _root = _links.Removed(_root, value);
        Count--;
        return true;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => SearchTreeExtremes.TryLeast(_root, out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => SearchTreeExtremes.TryGreatest(_root, out value);

    private sealed class PlainNode(TValue value) : ColoredNode<PlainNode, TValue>(value);

    private readonly struct NothingKept : ISearchNodeKind<PlainNode, TValue>
    {
        public static PlainNode Leaf(TValue value) => new(value);

        public static void Refresh(PlainNode node)
        {
        }
    }
}
