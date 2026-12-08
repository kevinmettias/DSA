using System.Diagnostics.CodeAnalysis;

namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The tree tier's policy for FoldIteration (program S, S14): a tree reaches each vertex once, so there is
// nothing to remember and nothing to refuse. It lets the tree fold walk FoldIteration's explicit frames -
// with a cursor over its children - without the DAG tier's memo.
internal readonly struct UnmemoizedFold<TNode, TResult> : IFoldMemo<TNode, TResult>
    where TNode : notnull
{
    public bool Aborted => false;

    public bool TryRecall(TNode node, [MaybeNullWhen(false)] out TResult result)
    {
        result = default;
        return false;
    }

    public bool TryOpen(TNode node) => true;

    public void Close(TNode node, TResult result)
    {
    }
}
