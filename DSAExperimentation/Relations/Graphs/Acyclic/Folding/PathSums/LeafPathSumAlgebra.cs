using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;

// The sum over the paths from a vertex down to a leaf, and no other. With plus and times it counts the leaves of a tree,
// with minimum and plus it is the depth of the nearest leaf, with maximum and plus the height again.
//
// It differs from DownwardPathSumAlgebra in one place: a path may end only at a vertex with no children. So a leaf is a case
// of its own, and a child that is not there cannot be treated as one with nothing below it. Taking 0 for the depth of a
// missing child is the well-known wrong answer to "minimum depth of a binary tree".
/// <summary>A fold algebra for the sum, over all paths from a vertex down to a leaf, of the product of the weights on each.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSemiring">Adds up paths, and multiplies along one.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
/// <param name="weight">What each vertex adds to a path.</param>
public readonly struct LeafPathSumAlgebra<TVertex, TSemiring, TValue, TWeight>(TWeight weight) : IFoldAlgebra<TVertex, TValue>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TWeight : struct, IVertexWeight<TVertex, TValue>
{
    /// <summary>No vertex, no path.</summary>
    public TValue Empty => TSemiring.Zero;

    /// <inheritdoc/>
    public TValue Combine(TVertex node, ReadOnlySpan<TValue> children)
    {
        if (children.IsEmpty)
        {
            return weight.Of(node);
        }

        var onwards = children[0];

        foreach (var child in children[1..])
        {
            onwards = TSemiring.Add(onwards, child);
        }

        return TSemiring.Multiply(weight.Of(node), onwards);
    }
}
