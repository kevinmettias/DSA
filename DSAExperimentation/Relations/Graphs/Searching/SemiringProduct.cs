using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Searching;

// Zero is no way at all: an edge that annihilates, or a min-plus sum past the type. It never reaches the vertex.
/// <summary>A way worth the semiring's product of its edges.</summary>
/// <typeparam name="TSemiring">The semiring.</typeparam>
/// <typeparam name="Element">The value type.</typeparam>
public readonly struct SemiringProduct<TSemiring, Element> : IWayExtension<Element, Element>
    where TSemiring : struct, ISemiringOperations<Element>
{
    /// <inheritdoc/>
    public bool TryExtend(Element way, Element edge, out Element longer)
    {
        longer = TSemiring.Multiply(way, edge);
        return !EqualityComparer<Element>.Default.Equals(longer, TSemiring.Zero);
    }
}
