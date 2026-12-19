using DSAExperimentation.DataStructures.Graphs.Dags.Trees;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees;

// The tree-tier adapter: carries a static ITreeTopology witness onto ITreeSuccessors,
// preserving the unique-ancestry promise that lets the tree-only walk and fold skip the
// visited set and the memo. The compile-time tier gate still selects the guard: only
// this adapter implements ITreeSuccessors, so a tree-only entry point that names it
// cannot be handed a weaker witness. It adds no check of its own: the realization
// (ARCHITECTURE.md §21.7) is whichever the adapted topology states - construction-preserved,
// validated, or the caller's precondition.
/// <summary>Presents a static <see cref="ITreeTopology{TNode,TChildren}"/> witness as an <see cref="ITreeSuccessors{TVertex,TChildren}"/> value.</summary>
/// <typeparam name="TTopology">The static topology witness being carried.</typeparam>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's adjacent vertices.</typeparam>
public readonly struct StaticTreeSuccessors<TTopology, TVertex, TChildren>
    : ITreeSuccessors<TVertex, TChildren>
    where TTopology : struct, ITreeTopology<TVertex, TChildren>
    where TVertex : class
    where TChildren : struct, IChildren<TVertex>
{
    /// <inheritdoc/>
    public TChildren Successors(TVertex vertex) => TTopology.GetChildren(vertex);
}
