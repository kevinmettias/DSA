namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The treap's balance as a policy of the composed search tree (program S, R6): the word is a random priority drawn
// once, when a value is actually added, from the caller's stream (§17.6c); a repair rotates a child with a smaller
// priority above its parent, and removal merges the node's children, the smaller priority on top. These are Treap's
// choices exactly, so over one script and one seed the two draw the same priorities and take the same shape.
// Removal merges rather than splicing a successor: the splice keeps heap order, but leaves the successor's value
// paired with a priority known to be smaller than its own, outside the treap's expected-depth argument.
/// <summary>The treap balance policy: random priorities kept in heap order by rotations, removal by merging.</summary>
public readonly struct PriorityBalance : ISearchTreeBalance
{
    private const string NoStreamMessage = "A priority balance needs the random stream its constructor takes.";

    private readonly Random _random;

    /// <summary>Creates the policy over the stream its priorities are drawn from.</summary>
    /// <param name="random">The stream node priorities are drawn from.</param>
    /// <exception cref="ArgumentNullException"><paramref name="random"/> is null.</exception>
    public PriorityBalance(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        _random = random;
    }

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The policy is the default value, with no stream.</exception>
    public int Fresh() => (_random ?? throw new InvalidOperationException(NoStreamMessage)).Next();

    /// <inheritdoc/>
    public void RefreshWord<TValue, TSummary>(SearchTreeNode<TValue, TSummary> node)
    {
    }

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary> Repair<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>
    {
        if (node.Left is { } left && left.Balance < node.Balance)
        {
            return rotator.RotateRight(node);
        }

        if (node.Right is { } right && right.Balance < node.Balance)
        {
            return rotator.RotateLeft(node);
        }

        return node;
    }

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary>? Remove<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary> => Merge(node.Left, node.Right, rotator);

    // Joins two subtrees whose every left value precedes every right value, keeping the heap order: the root with
    // the smaller priority stands above, and the other subtree merges into the side it belongs on.
    private static SearchTreeNode<TValue, TSummary>? Merge<TValue, TSummary, TRotator>(
        SearchTreeNode<TValue, TSummary>? left, SearchTreeNode<TValue, TSummary>? right, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>
    {
        if (left is null)
        {
            return right;
        }

        if (right is null)
        {
            return left;
        }

        if (left.Balance < right.Balance)
        {
            left.Right = Merge(left.Right, right, rotator);
            rotator.Refresh(left);
            return left;
        }

        right.Left = Merge(left, right.Left, rotator);
        rotator.Refresh(right);
        return right;
    }
}
