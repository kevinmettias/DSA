using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;


namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The DAG tier's policy: IDagTopology rules out cycles but not sharing, so a node reached along two
// paths is combined once and its result reused. The memo is a vertex property map (TMap): a
// HashVertexMap for any vertex type, or a DenseVertexMap when the universe's index is the vertex's
// own identity, so a dense DAG memoizes into an array with no hash. The map's storage is behind a
// reference, so the copies threaded down the recursion all read and write the same memo.
internal readonly struct MemoizedFold<TNode, TResult, TMap>(TMap completed)
    : IFoldMemo<TNode, TResult>
    where TNode : notnull
    where TMap : struct, IVertexMap<TNode, TResult>
{
    private readonly TMap _completed = completed;

    public bool Aborted => false;

    public bool TryRecall(TNode node, [MaybeNullWhen(false)] out TResult result) => _completed.TryGetValue(node, out result);

    public bool TryOpen(TNode node) => true;

    public void Close(TNode node, TResult result) => _completed.Set(node, result);
}
