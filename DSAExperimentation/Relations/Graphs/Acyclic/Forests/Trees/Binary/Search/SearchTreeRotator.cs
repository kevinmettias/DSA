using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

// The engine's half of the balance boundary (program S, R6): the rotations, through the shared BinaryTreeRotations,
// and the refresh of every node they rewire - the demoted node first, since it is now the promoted node's child -
// recomputing the policy's word and the augmentation's summary. Both are struct type arguments, so a refresh is
// two direct calls the JIT can inline.
internal readonly struct SearchTreeRotator<TValue, TSummary, TBalance, TAugment> : ISearchTreeRotator<TValue, TSummary>
    where TBalance : struct, ISearchTreeBalance
    where TAugment : struct, ISubtreeAugmentation<TValue, TSummary>
{
    private readonly TBalance _balance;

    internal SearchTreeRotator(TBalance balance) => _balance = balance;

    public SearchTreeNode<TValue, TSummary> RotateLeft(SearchTreeNode<TValue, TSummary> root)
    {
        var pivot = BinaryTreeRotations.RotateLeft(root);
        Refresh(root);
        Refresh(pivot);
        return pivot;
    }

    public SearchTreeNode<TValue, TSummary> RotateRight(SearchTreeNode<TValue, TSummary> root)
    {
        var pivot = BinaryTreeRotations.RotateRight(root);
        Refresh(root);
        Refresh(pivot);
        return pivot;
    }

    public void Refresh(SearchTreeNode<TValue, TSummary> node)
    {
        _balance.RefreshWord(node);
        var throughValue = TAugment.Combine(SummaryOf(node.Left), TAugment.Lift(node.Value));
        node.Summary = TAugment.Combine(throughValue, SummaryOf(node.Right));
    }

    internal static TSummary SummaryOf(SearchTreeNode<TValue, TSummary>? node) => node is null ? TAugment.Identity : node.Summary;
}
