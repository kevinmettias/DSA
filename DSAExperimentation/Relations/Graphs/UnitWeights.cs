using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// A graph with no weights seen as a weighted one, every edge carrying One. It is what lets a computation
// that counts ways - how many words a subshift has, how many paths join two vertices - be the one
// weighted step over the graph it already has, with no table of ones built anywhere.
/// <summary>Plain successors, seen as weighted edges of weight One.</summary>
/// <typeparam name="TSemiring">The algebra whose One every edge carries.</typeparam>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TChildren">The view over one vertex's children.</typeparam>
/// <typeparam name="TSuccessors">The graph asked which vertices a vertex leads to.</typeparam>
/// <param name="successors">The unweighted graph.</param>
public readonly struct UnitWeights<TSemiring, TValue, TChildren, TSuccessors>(TSuccessors successors)
    : IWeightedSuccessors<int, UnitEdges<TSemiring, TValue, TChildren>, TValue>
    where TSemiring : struct, ISemiring<TValue>
    where TChildren : struct, IChildren<int>
    where TSuccessors : struct, ISuccessors<int, TChildren>
{
    /// <inheritdoc/>
    public UnitEdges<TSemiring, TValue, TChildren> Successors(int vertex) => new(successors.Successors(vertex));
}
