namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The unbalanced configuration of the composed search tree (program S, R6): no word, no repair, removal by the
// successor - BinarySearchTree's choices as a policy. Its depth follows the insertion order, so ascending values
// make it a path; balance buys depth, not correctness, which is why the ordered-set laws hold under it unchanged.
/// <summary>The balance policy that never rebalances: the plain binary search tree.</summary>
public readonly struct NoBalance : ISearchTreeBalance
{
    /// <inheritdoc/>
    public int Fresh() => 0;

    /// <inheritdoc/>
    public void RefreshWord<TValue, TSummary>(SearchTreeNode<TValue, TSummary> node)
    {
    }

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary> Repair<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary> => node;

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary>? Remove<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary> => SuccessorSplice.Remove(node, rotator, this);
}
