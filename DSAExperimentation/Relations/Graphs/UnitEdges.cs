using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Relations.Graphs;

// A vertex's plain children seen as weighted edges, each carrying the semiring's One. An edge of weight
// One extends a way without changing it, so a graph with no weights is the weighted graph whose every
// edge is One, and a count of ways is what the weighted step then computes.
/// <summary>One vertex's children, as edges of weight One.</summary>
/// <typeparam name="TSemiring">The algebra whose One every edge carries.</typeparam>
/// <typeparam name="TValue">The weight type.</typeparam>
/// <typeparam name="TChildren">The view over the vertex's children.</typeparam>
/// <param name="children">The children to present as edges.</param>
public readonly struct UnitEdges<TSemiring, TValue, TChildren>(TChildren children) : IEdges<int, TValue>
    where TSemiring : struct, ISemiring<TValue>
    where TChildren : struct, IChildren<int>
{
    /// <inheritdoc/>
    public int Count => children.Count;

    /// <inheritdoc/>
    public (TValue Data, int Target) Get(int index) => (TSemiring.One, children.Get(index));
}
