using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

// The sum over all paths that begin at a vertex and go down any number of steps, none included. The value of a path is the
// product of the weights on it. What "sum" and "product" are is the semiring's to say, and with it this one fold is
//
//   the size of a tree           plus and times, every weight 1: each vertex is the end of one path
//   its height in vertices       maximum and plus, every weight 1: the longest path
//   the number of ways down      plus and times over a graph that is no tree: a shared vertex counts once for each way to it
//   the best sum on a way down   maximum and plus, the vertex's own value as its weight
//
// A path that begins here either ends here or goes on below one of the children, so the sum is the weight times (one plus
// the sums of the children). Multiplication distributes over addition, which is what lets the weight stand in front once.
/// <summary>A fold algebra for the sum, over all paths down from a vertex, of the product of the weights on each.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
/// <param name="weight">What each vertex adds to a path.</param>
public readonly struct DownwardPathSumAlgebra<TVertex, TSemiring, TValue, TWeight>(TWeight weight) : IFoldAlgebra<TVertex, TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TWeight : struct, IVertexWeight<TVertex, TValue>
{
    /// <summary>No vertex, no path.</summary>
    public TValue Empty => TSemiring.Zero;

    /// <inheritdoc/>
    public TValue Combine(TVertex node, ReadOnlySpan<TValue> children)
    {
        var onwards = TSemiring.One;

        foreach (var child in children)
        {
            onwards = TSemiring.Add(onwards, child);
        }

        return TSemiring.Multiply(weight.Of(node), onwards);
    }
}
