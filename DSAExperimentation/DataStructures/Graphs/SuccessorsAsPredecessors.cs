namespace DSAExperimentation.DataStructures.Graphs;

// The general reverse relation for a symmetric graph (program S; the injected arm of IPredecessors): when every edge is
// given both ways - an undirected graph - a vertex's predecessors are its successors, so any successor relation, its
// type a type argument, answers the reverse question with nothing built and nothing stored. IPredecessors' law holds
// only for a symmetric relation; on a directed graph this answers the forward question, so a caller states the symmetry.
/// <summary>The predecessors of a symmetric relation's vertices, which are their successors.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSuccessors">The symmetric successor relation.</typeparam>
/// <typeparam name="TChildren">Its children view.</typeparam>
/// <param name="successors">The relation, every edge given both ways.</param>
public readonly struct SuccessorsAsPredecessors<TVertex, TSuccessors, TChildren>(TSuccessors successors) : IPredecessors<TVertex, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    /// <inheritdoc/>
    public TChildren Predecessors(TVertex vertex) => successors.Successors(vertex);
}
