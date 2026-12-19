using DSAExperimentation.DataStructures.Graphs.Dags;

namespace DSAExperimentation.DataStructures.Graphs.Dags;

// The DAG-tier adapter: carries a static IDagTopology witness onto IDagSuccessors, so
// the acyclicity-and-sharing tier's engines keep their weaker defense-skipping promise.
// Stateless like StaticGraphSuccessors, and inlined the same way. It adds no check: the
// acyclicity realization (ARCHITECTURE.md §21.7) is the adapted topology's.
/// <summary>Presents a static <see cref="IDagTopology{TNode,TChildren}"/> witness as an <see cref="IDagSuccessors{TVertex,TChildren}"/> value.</summary>
/// <typeparam name="TTopology">The static topology witness being carried.</typeparam>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's adjacent vertices.</typeparam>
public readonly struct StaticDagSuccessors<TTopology, TVertex, TChildren>
    : IDagSuccessors<TVertex, TChildren>
    where TTopology : struct, IDagTopology<TVertex, TChildren>
    where TVertex : class
    where TChildren : struct, IChildren<TVertex>
{
    /// <inheritdoc/>
    public TChildren Successors(TVertex vertex) => TTopology.GetChildren(vertex);
}
