using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

// The sum over all paths of a tree, wherever they begin and end. With maximum and plus and every weight 1 it is the number
// of vertices on the longest path, one more than the diameter; with the vertices' own values as weights it is the greatest
// path sum; with plus and times it counts the paths, and those are n(n + 1)/2, since two vertices of a tree have one path
// between them and a single vertex is a path as well.
//
// Every path has one topmost vertex. Below it hang at most two arms, in different children. So the paths whose top is this
// vertex are the weight times (one, plus the arm in one child, plus the product of the arms in two), and the children are
// read once from left to right: each new arm is joined to all that came before it, "no arm" among them.
//
// Only in a tree are two arms sure to have no vertex in common. In a graph where children share a descendant, two arms may
// meet again, and what this counts is then no path. TreeMetrics.Diameter asks for a tree for the same reason.
// The product has to commute, because the arm of the earlier child stands first whichever way the path is gone.
/// <summary>A fold algebra for the sum, over all paths of a tree, of the product of the weights on each.</summary>
/// <typeparam name="TNode">The vertex type.</typeparam>
/// <typeparam name="TSemiring">Adds up paths, and multiplies along one; the product commutes.</typeparam>
/// <typeparam name="TValue">The value of a path.</typeparam>
/// <typeparam name="TWeight">What each vertex adds to a path.</typeparam>
/// <param name="weight">What each vertex adds to a path.</param>
public readonly struct PathSumAlgebra<TNode, TSemiring, TValue, TWeight>(TWeight weight) : IFoldAlgebra<TNode, PathSums<TValue>>
    where TSemiring : struct, ISemiringOperations<TValue>
    where TWeight : struct, IVertexWeight<TNode, TValue>
{
    /// <summary>No vertex, no path.</summary>
    public PathSums<TValue> Empty => new(TSemiring.Zero, TSemiring.Zero);

    /// <inheritdoc/>
    public PathSums<TValue> Combine(TNode node, ReadOnlySpan<PathSums<TValue>> children)
    {
        var arms = TSemiring.One;
        var joined = TSemiring.One;
        var below = TSemiring.Zero;

        foreach (var child in children)
        {
            joined = TSemiring.Add(joined, TSemiring.Multiply(arms, child.Downward));
            arms = TSemiring.Add(arms, child.Downward);
            below = TSemiring.Add(below, child.Anywhere);
        }

        var own = weight.Of(node);

        return new(TSemiring.Multiply(own, arms), TSemiring.Add(TSemiring.Multiply(own, joined), below));
    }
}
