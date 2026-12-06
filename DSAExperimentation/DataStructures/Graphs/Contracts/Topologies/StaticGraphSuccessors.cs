using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;

namespace DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

// Carries a static IGraphTopology witness onto the instance ISuccessors path, so every
// existing witness and contract reaches the retargeted engines unchanged. The struct
// holds nothing: its default value is its only value, and each call forwards to the
// witness's static abstract member. The engines constrain TSuccessors to struct, so the
// forwarding method is a constrained direct call the JIT inlines into the walk, leaving
// no adapter frame - the proof P2.2-W1 records.
/// <summary>Presents a static <see cref="IGraphTopology{TNode,TChildren}"/> witness as an <see cref="ISuccessors{TVertex,TChildren}"/> value.</summary>
/// <typeparam name="TTopology">The static topology witness being carried.</typeparam>
/// <typeparam name="TVertex">A vertex of the topology.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's adjacent vertices.</typeparam>
public readonly struct StaticGraphSuccessors<TTopology, TVertex, TChildren>
    : ISuccessors<TVertex, TChildren>
    where TTopology : struct, IGraphTopology<TVertex, TChildren>
    where TVertex : class
    where TChildren : struct, IChildren<TVertex>
{
    /// <inheritdoc/>
    public TChildren Successors(TVertex vertex) => TTopology.GetChildren(vertex);
}
