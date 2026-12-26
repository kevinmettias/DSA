using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

namespace DSAExperimentation.Recursion.Recurrences;

// A walk goes from vertex to vertex and may end wherever an end is worth something. So what a vertex gives is what it is worth
// to end there, and for each edge the edge's weight times what its other side gives. In plus and times this counts the walks,
// in minimum and plus it finds the cheapest, in maximum and plus the best, and over a line whose edges are the ways to take a
// few steps at once it is most of what is called dynamic programming in one dimension.
//
// A vertex without edges is no end by that alone. An amount that no coin fits into is one where every walk is lost.
//
// It needs a graph without cycles, as every fold does. How often a vertex is worked out is up to the recursion it is given.
/// <summary>The sum over all walks from a vertex, of the product of the weights on each and of what its end is worth, as a recurrence.</summary>
/// <typeparam name="TWeighted">Finds the edges out of a vertex.</typeparam>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TEdges">The edges out of one vertex.</typeparam>
/// <typeparam name="TEnds">What it is worth to end at a vertex.</typeparam>
/// <typeparam name="TSemiring">Adds up walks, and multiplies along one.</typeparam>
/// <typeparam name="TValue">What a walk is worth.</typeparam>
/// <param name="weighted">Finds the edges out of a vertex.</param>
/// <param name="ends">What it is worth to end at a vertex, or the semiring's zero where no walk may end.</param>
public sealed class WalkSumRecurrence<TWeighted, TVertex, TEdges, TEnds, TSemiring, TValue>(TWeighted weighted, TEnds ends) : IRecurrence<TVertex, TValue>
    where TWeighted : struct, IWeightedSuccessors<TVertex, TEdges, TValue>
    where TVertex : notnull
    where TEdges : struct, IEdges<TVertex, TValue>
    where TEnds : struct, IVertexWeight<TVertex, TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
{
    /// <inheritdoc/>
    public TValue Replay(TVertex state, IRecurrence<TVertex, TValue> rest)
    {
        var edges = weighted.Successors(state);
        var sum = ends.Of(state);

        for (var index = 0; index < edges.Count; index++)
        {
            var (weight, target) = edges.Get(index);
            sum = TSemiring.Add(sum, TSemiring.Multiply(weight, rest.Replay(target, rest)));
        }

        return sum;
    }
}
