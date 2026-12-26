using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Relations.Graphs.Folding;

// "The greatest of something over all vertices", "at how many vertices does it hold", "the product over all vertices": each
// vertex gives a share, and the shares are combined. The share is the only thing that belongs to the question. For the
// diameter of a binary tree it is the sum of the heights of the two sides, for its balance their difference, and in both the
// greatest is kept.
//
// The shares of the children's subtrees come first, in child order, and the vertex's own is last. That is the order in which
// a walk finishes the vertices, so the monoid need not commute, and a total that is kept beside the walk
// (AssistedFold.KeptAside) meets the shares in the same order.
/// <summary>Combines a share from every vertex of a tree into one total.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="THelp">The result of the fold that the shares are read off.</typeparam>
/// <typeparam name="TTotal">The type of a share and of the total.</typeparam>
/// <typeparam name="TShare">What each vertex adds.</typeparam>
/// <typeparam name="TMonoid">Combines two totals.</typeparam>
/// <param name="share">What each vertex adds.</param>
public readonly struct GatheredShares<TVertex, THelp, TTotal, TShare, TMonoid>(TShare share)
    : IAssistedFoldAlgebra<TVertex, THelp, TTotal>
    where TShare : struct, IVertexShare<TVertex, THelp, TTotal>
    where TMonoid : struct, IMonoid<TTotal>
{
    /// <summary>No vertex adds anything.</summary>
    public TTotal Empty => TMonoid.Identity;

    /// <inheritdoc/>
    public TTotal Combine(TVertex vertex, THelp help, ReadOnlySpan<THelp> childHelps, ReadOnlySpan<TTotal> children)
    {
        var below = TMonoid.Identity;

        foreach (var child in children)
        {
            below = TMonoid.Combine(below, child);
        }

        return TMonoid.Combine(below, share.Of(vertex, help, childHelps));
    }
}
