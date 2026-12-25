using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.OrderedSets;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The general end of the ordered-set family (program S, R6; ARCHITECTURE 21.15): one binary search tree whose
// order, balance and augmentation are each a type argument - the order a struct comparer (S12), the balance an
// ISearchTreeBalance policy, the augmentation an ISubtreeAugmentation monoid - over one node layout. Search,
// insertion and deletion are written once; a change below a node refreshes it and hands it to the policy's repair
// on the way up, and the rotations the policy asks for refresh what they rewire. The dedicated trees stay beside it
// as the rungs that eliminate these dimensions: BinarySearchTree is NoBalance written in, AvlTree<TValue, TComparer>
// HeightBalance, Treap PriorityBalance, OrderStatisticTreap PriorityBalance with SubtreeSize.
//
// The engine recurses once per level, as AvlTree does, so its depth is the tree's height: logarithmic under AVL,
// expected logarithmic under the treap, and as deep as the tree is large under NoBalance on sorted input.
/// <summary>A binary search tree whose order, balance policy and subtree augmentation are each a type argument.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
/// <typeparam name="TComparer">The order, a struct comparer.</typeparam>
/// <typeparam name="TBalance">The balance policy.</typeparam>
/// <typeparam name="TAugment">The augmentation, a monoid over the summaries.</typeparam>
/// <typeparam name="TSummary">The summary each node keeps of its subtree.</typeparam>
public sealed class ComposedSearchTree<TValue, TComparer, TBalance, TAugment, TSummary> : IRemovableOrderedSet<TValue>
    where TComparer : struct, IComparer<TValue>
    where TBalance : struct, ISearchTreeBalance
    where TAugment : struct, ISubtreeAugmentation<TValue, TSummary>
{
    private readonly TComparer _comparer;
    private readonly TBalance _balance;
    private readonly SearchTreeRotator<TValue, TSummary, TBalance, TAugment> _rotator;
    private int _count;

    /// <inheritdoc/>
    public int Count => _count;

    // The root, for the order-statistic tree's descents and the tests' invariant walk.
    internal SearchTreeNode<TValue, TSummary>? Root { get; private set; }

    // The longest root-to-leaf path in nodes, by a walk: zero for an empty tree.
    internal int Height => HeightOf(Root);

    /// <summary>Creates an empty tree over an order and a balance policy.</summary>
    /// <param name="comparer">The order the tree keeps.</param>
    /// <param name="balance">The balance policy, such as a priority balance over its random stream.</param>
    public ComposedSearchTree(TComparer comparer, TBalance balance)
    {
        _comparer = comparer;
        _balance = balance;
        _rotator = new(balance);
    }

    /// <inheritdoc/>
    public void Insert(TValue value)
    {
        Root = Insert(Root, value, out var added);

        if (added)
        {
            _count++;
        }
    }

    /// <inheritdoc/>
    public bool Has(TValue value)
    {
        var node = Root;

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
        Root = Delete(Root, value, out var removed);

        if (removed)
        {
            _count--;
        }

        return removed;
    }

    /// <inheritdoc/>
    public bool TryGetMinimum(out TValue value) => TryRead(SearchTreeExtremes.Leftmost(Root), out value);

    /// <inheritdoc/>
    public bool TryGetMaximum(out TValue value) => TryRead(SearchTreeExtremes.Rightmost(Root), out value);

    private static bool TryRead(SearchTreeNode<TValue, TSummary>? node, out TValue value)
    {
        if (node is null)
        {
            // The TryGet contract: value means nothing when this returns false.
            value = default!;
            return false;
        }

        value = node.Value;
        return true;
    }

    private static int HeightOf(SearchTreeNode<TValue, TSummary>? node)
    {
        if (node is null)
        {
            return 0;
        }

        return 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));
    }

    private SearchTreeNode<TValue, TSummary> Insert(SearchTreeNode<TValue, TSummary>? node, TValue value, out bool added)
    {
        added = node is null;

        if (node is null)
        {
            return NewLeaf(value);
        }

        var order = _comparer.Compare(value, node.Value);

        if (order < 0)
        {
            node.Left = Insert(node.Left, value, out added);
        }
        else if (order > 0)
        {
            node.Right = Insert(node.Right, value, out added);
        }

        return added ? Restore(node) : node;
    }

    private SearchTreeNode<TValue, TSummary> NewLeaf(TValue value)
    {
        var leaf = new SearchTreeNode<TValue, TSummary>(value, _balance.Fresh(), TAugment.Lift(value));
        _rotator.Refresh(leaf);
        return leaf;
    }

    private SearchTreeNode<TValue, TSummary>? Delete(SearchTreeNode<TValue, TSummary>? node, TValue value, out bool removed)
    {
        removed = false;

        if (node is null)
        {
            return null;
        }

        var order = _comparer.Compare(value, node.Value);

        if (order == 0)
        {
            removed = true;
            return _balance.Remove(node, _rotator);
        }

        if (order < 0)
        {
            node.Left = Delete(node.Left, value, out removed);
        }
        else
        {
            node.Right = Delete(node.Right, value, out removed);
        }

        return removed ? Restore(node) : node;
    }

    // A child of this node changed: refresh it from its children, then let the policy repair it.
    private SearchTreeNode<TValue, TSummary> Restore(SearchTreeNode<TValue, TSummary> node)
    {
        _rotator.Refresh(node);
        return _balance.Repair(node, _rotator);
    }
}
