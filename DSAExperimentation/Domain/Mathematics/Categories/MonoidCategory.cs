using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Categories;

// A monoid as a one-object category: the single object is OneObject, the morphisms are the monoid's
// elements, Identity is the monoid's Identity, and Compose(after, before) combines before then after
// with the monoid's associative Combine. The category unit and associativity laws are IMonoid's, so
// every existing monoid witness is already a category without changing.
/// <summary>A monoid viewed as a category with one object.</summary>
/// <typeparam name="TMonoid">The monoid witness.</typeparam>
/// <typeparam name="TElement">The monoid's element (and the category's morphism) type.</typeparam>
public readonly struct MonoidCategory<TMonoid, TElement> : ICategory<OneObject, TElement>
    where TMonoid : struct, IMonoid<TElement>
{
    /// <inheritdoc/>
    public static OneObject Source(TElement morphism) => default;

    /// <inheritdoc/>
    public static OneObject Target(TElement morphism) => default;

    /// <inheritdoc/>
    public static TElement Identity(OneObject value) => TMonoid.Identity;

    /// <inheritdoc/>
    public static TElement Compose(TElement after, TElement before) => TMonoid.Combine(before, after);
}
