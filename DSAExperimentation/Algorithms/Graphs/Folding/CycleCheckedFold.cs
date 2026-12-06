using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;


namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The graph tier's policy: nothing is promised, so it memoizes as MemoizedFold does and also tracks
// the nodes still on the recursion path. Meeting one of those again is a true cycle - a node whose
// result would depend on itself - and the fold is aborted rather than handed a wrong answer.
//
// The memo and the path are vertex property maps (TMap, TSet), hashed or dense, whose storage is
// shared by every copy. The policy is copied as FoldRecursion threads it down the recursion, so the
// cycle flag cannot be a field of the struct itself: it lives in a small ledger the struct points at,
// and every copy sees a cycle the moment any copy finds one. A default value has no ledger and throws
// on first use.
internal readonly struct CycleCheckedFold<TNode, TResult, TMap, TSet> : IFoldMemo<TNode, TResult>
    where TNode : notnull
    where TMap : struct, IVertexMap<TNode, TResult>
    where TSet : struct, IVertexSet<TNode>
{
    private readonly TMap _completed;
    private readonly TSet _inProgress;
    private readonly Ledger _ledger;

    public bool Aborted => _ledger.CycleFound;

    public CycleCheckedFold(TMap completed, TSet inProgress)
    {
        _completed = completed;
        _inProgress = inProgress;
        _ledger = new Ledger();
    }

    public bool TryRecall(TNode node, [MaybeNullWhen(false)] out TResult result) => _completed.TryGetValue(node, out result);

    // A node already on the path is a cycle; recording it here is what makes every copy abort.
    public bool TryOpen(TNode node)
    {
        if (_inProgress.Add(node))
        {
            return true;
        }

        _ledger.CycleFound = true;

        return false;
    }

    public void Close(TNode node, TResult result)
    {
        _inProgress.Remove(node);
        _completed.Set(node, result);
    }

    private sealed class Ledger
    {
        public bool CycleFound { get; set; }
    }
}
