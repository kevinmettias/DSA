using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Fuzzy;

/// <summary>A t-norm: a commutative monoid on a truth lattice with top its identity.</summary>
/// <typeparam name="TElement">The truth value type.</typeparam>
public interface ITNorm<TElement> : IMonoid<TElement>
{
    /// <summary>The top truth value, the identity of the t-norm.</summary>
    static abstract TElement Top { get; }
}
