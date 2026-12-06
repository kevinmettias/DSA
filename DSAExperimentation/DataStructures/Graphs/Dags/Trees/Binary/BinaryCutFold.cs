using System.Diagnostics.CodeAnalysis;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;

namespace DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

// The fold that stops: a vertex the algebra settles is not descended into, and one it does not
// settle has its two children folded, left then right, and combined. It is the shape of every
// segment tree recursion - build, point update, range query and range update are four algebras over
// it (SegmentTree) - and of any search that prunes a subtree it can answer from the vertex alone.
//
// A child is offered to TryCut in its parent's frame, before any call is made for it, so a settled
// child costs an inlined test rather than a recursive call. A segment tree query meets O(log n)
// unsettled vertices and settles the rest of what it touches, so it makes O(log n) calls where a
// recursion that calls first and tests second makes twice as many.
//
// Filed with the tree helpers in DataStructures, beside ParentChain, because the structures whose
// operations it is sit in this tier and may not read Algorithms/. The recursion is as deep as the
// tree; a segment tree's is O(log n).
/// <summary>Folds a full binary tree bottom-up, stopping at every vertex the algebra can settle alone.</summary>
public static class BinaryCutFold
{
    private const string UnsettledLeafMessage = "The fold reached a leaf the algebra did not settle; a leaf has no children to combine.";

    /// <summary>Folds the tree below a vertex, settling what the algebra can without descending.</summary>
    /// <param name="root">The vertex to fold from.</param>
    /// <param name="split">The tree's binary successor witness.</param>
    /// <param name="algebra">What the fold settles and how it combines.</param>
    /// <returns>The root's result.</returns>
    /// <exception cref="InvalidOperationException">The fold reached a leaf the algebra did not settle.</exception>
    public static TResult Fold<TVertex, TSplit, TAlgebra, TResult>(TVertex root, TSplit split, TAlgebra algebra)
        where TVertex : notnull
        where TSplit : struct, IBinarySplit<TVertex>
        where TAlgebra : struct, IBinaryCutAlgebra<TVertex, TResult>
        => algebra.TryCut(root, out var settled)
            ? settled
            : Descend<TVertex, TSplit, TAlgebra, TResult>(root, split, algebra);

    private static TResult Descend<TVertex, TSplit, TAlgebra, TResult>(TVertex vertex, TSplit split, TAlgebra algebra)
        where TVertex : notnull
        where TSplit : struct, IBinarySplit<TVertex>
        where TAlgebra : struct, IBinaryCutAlgebra<TVertex, TResult>
    {
        algebra.Enter(vertex);

        if (!split.TrySplit(vertex, out var left, out var right))
        {
            ThrowUnsettledLeaf();
        }

        var leftResult = algebra.TryCut(left, out var leftSettled)
            ? leftSettled
            : Descend<TVertex, TSplit, TAlgebra, TResult>(left, split, algebra);
        var rightResult = algebra.TryCut(right, out var rightSettled)
            ? rightSettled
            : Descend<TVertex, TSplit, TAlgebra, TResult>(right, split, algebra);

        return algebra.Combine(vertex, leftResult, rightResult);
    }

    [DoesNotReturn]
    private static void ThrowUnsettledLeaf() => throw new InvalidOperationException(UnsettledLeafMessage);
}
