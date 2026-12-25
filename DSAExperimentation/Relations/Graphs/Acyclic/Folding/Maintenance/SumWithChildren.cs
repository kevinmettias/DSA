using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

/// <summary>The fold in which a vertex combines a value of its own with the results of its children, from the first on.</summary>
/// <typeparam name="Element">The result of a vertex.</typeparam>
/// <typeparam name="TMonoid">How results are combined.</typeparam>
/// <param name="ownValue">The value of a vertex.</param>
public readonly struct SumWithChildren<Element, TMonoid>(Func<int, Element> ownValue) : IFoldAlgebra<int, Element>
    where TMonoid : struct, IMonoid<Element>
{
    /// <summary>Gets the neutral element.</summary>
    public Element Empty => TMonoid.Identity;

    /// <inheritdoc/>
    public Element Combine(int node, ReadOnlySpan<Element> children)
    {
        var sum = ownValue(node);

        foreach (var child in children)
        {
            sum = TMonoid.Combine(sum, child);
        }

        return sum;
    }
}
