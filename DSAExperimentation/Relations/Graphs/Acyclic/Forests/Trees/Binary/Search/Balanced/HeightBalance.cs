namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// AVL's balance as a policy of the composed search tree (program S, R6): the word is the node's height, a leaf's
// one; a repair rotates where the children's heights differ by more than one, twice when the inner grandchild is
// the taller, and removal splices the successor. These are AvlTree's choices exactly - its double-rotation test,
// its successor removal - so over one script the two trees take the same shape, which the tests check by height.
/// <summary>The AVL balance policy: heights, and single or double rotations where they differ by more than one.</summary>
public readonly struct HeightBalance : ISearchTreeBalance
{
    /// <inheritdoc/>
    public int Fresh() => 1;

    /// <inheritdoc/>
    public void RefreshWord<TValue, TSummary>(SearchTreeNode<TValue, TSummary> node) =>
        node.Balance = 1 + Math.Max(HeightOf(node.Left), HeightOf(node.Right));

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary> Repair<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary>
    {
        var lean = HeightOf(node.Left) - HeightOf(node.Right);

        if (lean > 1 && node.Left is { } left)
        {
            if (HeightOf(left.Left) < HeightOf(left.Right))
            {
                node.Left = rotator.RotateLeft(left);
            }

            return rotator.RotateRight(node);
        }

        if (lean < -1 && node.Right is { } right)
        {
            if (HeightOf(right.Left) > HeightOf(right.Right))
            {
                node.Right = rotator.RotateRight(right);
            }

            return rotator.RotateLeft(node);
        }

        return node;
    }

    /// <inheritdoc/>
    public SearchTreeNode<TValue, TSummary>? Remove<TValue, TSummary, TRotator>(SearchTreeNode<TValue, TSummary> node, TRotator rotator)
        where TRotator : struct, ISearchTreeRotator<TValue, TSummary> => SuccessorSplice.Remove(node, rotator, this);

    private static int HeightOf<TValue, TSummary>(SearchTreeNode<TValue, TSummary>? node) => node?.Balance ?? 0;
}
