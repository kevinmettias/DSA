using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

// Every path of a tree has one topmost vertex, so the sum over all paths is the total of this over the vertices. It needs the
// sums over the paths down from the children, which are DownwardPathSumAlgebra's. PathSumAlgebra is the two in one pass.
/// <summary>The sum over the paths whose topmost vertex is a given one, read off the sums over the paths down.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSemiring">Adds up paths, and multiplies along one; the product commutes.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
/// <param name="weight">What each vertex adds to a path.</param>
public readonly struct JoinedArms<TVertex, TSemiring, TValue, TWeight>(TWeight weight) : IVertexShare<TVertex, TValue, TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TWeight : struct, IVertexWeight<TVertex, TValue>
{
    /// <inheritdoc/>
    public TValue Of(TVertex vertex, TValue help, ReadOnlySpan<TValue> childHelps)
    {
        var arms = Arms<TSemiring, TValue>.None;

        foreach (var arm in childHelps)
        {
            arms = arms.And(arm);
        }

        return TSemiring.Multiply(weight.Of(vertex), arms.TwoAtMost);
    }
}
