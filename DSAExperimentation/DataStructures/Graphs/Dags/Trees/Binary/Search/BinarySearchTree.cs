using DSAExperimentation.DataStructures.Capabilities.OrderedSets;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary.Search;

// No new Topology witness, and no Representation change beyond reusing
// BinaryTreeNode<TValue> as-is (phase 1). BST ordering looks like Heap's
// Min-vs-Max axis (a re-derived-every-step comparison deciding control flow,
// §5's table row 1) but fails the sharper test §10.1 already gives for exactly
// this trap: does the choice change the observable OUTPUT, or only how it's
// reached? There is no second, library-enumerated "kind" of BST the way
// MaxHeapOrder is a real alternative to MinHeapOrder (which changes which value
// Pop() returns) - a "descending" BST is the same structure under a reversed
// IComparer<TValue>, the identical reversal move IComparer<T> already supports
// for BinarySearch/HashMap. So ordering stays a plain runtime IComparer<TValue>
// field, the same open bucket §9.2 already puts BinarySearch's comparer in - not
// a new IBstOrder<TValue> witness. The BST-ordered invariant itself needs no
// witness either, for the same reason DisjointSet's equivalence-relation
// invariant (§10.2) and HashMap's "at most one value per key" (§4.1) don't: a
// correct Insert/TryDelete cannot produce a non-BST-ordered tree through this
// type's own public surface, and no caller input can violate it (unlike
// BinarySearch's sortedness, which a caller does control and can violate).
//
// Insert/TryDelete/Has are hardwired directly against BinaryTreeNode<TValue>.
// Left/Right, not generic over IChildren/ITreeTopology - the identical reasoning
// InOrderTraversal's own doc comment already gives (a compacted IChildren view
// throws away exactly the left-vs-right positional identity routing a
// comparison result into the correct child slot needs). Per ARCHITECTURE.md §5
// step 7/§13.5 that means these co-locate under DataStructures/BinaryTree/, not
// Algorithms/ - InOrderTraversal.cs's own placement is the direct precedent.
//
// Plain, non-self-balancing BST: height is O(log n) for balanced insertion order
// but degrades to O(n) for adversarial order (e.g. ascending input), and
// recursive TryDelete risks a StackOverflowException at that depth on large,
// unbalanced inputs - an unenforced Representation/Complexity law, the same
// shape as HeapArray's O(1)-Get assumption (§8) or BinarySearch's sortedness
// precondition (§9.1). Self-balancing is out of scope here.
/// <summary>A binary search tree of distinct values ordered by a comparer, with no self-balancing.</summary>
public sealed class BinarySearchTree<TValue> : IRemovableOrderedSet<TValue>
    where TValue : IComparable<TValue>
{
    private readonly IComparer<TValue> _comparer;
    private BinaryTreeNode<TValue>? _root;
    private int _count;

    /// <summary>The number of values in the tree.</summary>
    public int Count => _count;

    /// <summary>
    /// The root node, or null when the tree is empty; Insert and TryDelete change its nodes in place.
    /// </summary>
    public BinaryTreeNode<TValue>? Root => _root;

    public BinarySearchTree()
        : this(Comparer<TValue>.Default)
    {
    }

    public BinarySearchTree(IComparer<TValue> comparer) => _comparer = comparer;

    // A loop, like every operation here: the tree keeps no balance, so values added in order
    // make it as deep as it is large, and a call for each level would run out of stack.
    /// <summary>Adds a value, unless the tree already holds one its comparer finds equal.</summary>
    /// <param name="value">The value to add.</param>
    public void Insert(TValue value)
    {
        if (_root is null)
        {
            _root = new BinaryTreeNode<TValue>(value);
            _count++;
            return;
        }

        var insertionPoint = FindInsertionPoint(_root, value);

        if (insertionPoint is { } point)
        {
            InsertChild(point.Parent, point.Side, value);
        }
    }

    // Null return means value already exists (duplicate, no-op) - the loop always
    // stops at either an equal node or an empty child slot.
    private (BinaryTreeNode<TValue> Parent, ChildSide Side)? FindInsertionPoint(
        BinaryTreeNode<TValue> root, TValue value)
    {
        var node = root;

        // Stops via one of the two returns below: an equal value found, or an
        // empty child slot reached - both unavoidable within a finite tree.
        while (true)
        {
            var comparison = _comparer.Compare(value, node.Value);

            if (comparison == 0)
            {
                return null;
            }

            var (side, next) = NextStep(node, comparison);

            if (next is null)
            {
                return (node, side);
            }

            node = next;
        }
    }

    private static (ChildSide Side, BinaryTreeNode<TValue>? Next) NextStep(BinaryTreeNode<TValue> node, int comparison)
    {
        var side = comparison < 0 ? ChildSide.Left : ChildSide.Right;
        return (side, side == ChildSide.Left ? node.Left : node.Right);
    }

    private void InsertChild(BinaryTreeNode<TValue> parent, ChildSide side, TValue value)
    {
        var child = new BinaryTreeNode<TValue>(value);

        if (side == ChildSide.Left)
        {
            parent.Left = child;
        }
        else
        {
            parent.Right = child;
        }

        _count++;
    }

    /// <summary>Checks whether the tree holds a value its comparer finds equal to a given one.</summary>
    /// <param name="value">The value to look for.</param>
    /// <returns><c>true</c> when an equal value is in the tree; otherwise <c>false</c>.</returns>
    public bool Has(TValue value)
    {
        var node = _root;

        while (node is not null)
        {
            var comparison = _comparer.Compare(value, node.Value);

            if (comparison == 0)
            {
                return true;
            }

            node = comparison < 0 ? node.Left : node.Right;
        }

        return false;
    }

    // A node with at most one child gives its place to that child. One with two takes the value of
    // its in-order successor, the least of the right subtree, which has no left child and is
    // removed in its stead.
    /// <summary>Removes the value its comparer finds equal to a given one, if the tree holds one.</summary>
    /// <param name="value">The value to remove.</param>
    /// <returns>
    /// <c>true</c> when a value was removed; <c>false</c> when none was equal, leaving the tree unchanged.
    /// </returns>
    public bool TryDelete(TValue value)
    {
        var (parent, node) = Find(value);

        if (node is null)
        {
            return false;
        }

        if (node.Left is not null && node.Right is not null)
        {
            var emptied = node;
            (parent, node) = (node, node.Right);

            while (node.Left is not null)
            {
                (parent, node) = (node, node.Left);
            }

            emptied.Value = node.Value;
        }

        PutInPlaceOf(node, parent, node.Left ?? node.Right);
        _count--;
        return true;
    }

    private (BinaryTreeNode<TValue>? Parent, BinaryTreeNode<TValue>? Node) Find(TValue value)
    {
        BinaryTreeNode<TValue>? parent = null;
        var node = _root;

        while (node is not null)
        {
            var comparison = _comparer.Compare(value, node.Value);

            if (comparison == 0)
            {
                break;
            }

            (parent, node) = (node, NextStep(node, comparison).Next);
        }

        return (parent, node);
    }

    private void PutInPlaceOf(BinaryTreeNode<TValue> node, BinaryTreeNode<TValue>? parent, BinaryTreeNode<TValue>? child)
    {
        if (parent is null)
        {
            _root = child;
        }
        else if (parent.Left == node)
        {
            parent.Left = child;
        }
        else
        {
            parent.Right = child;
        }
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
}
