using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Grothendieck;

// The formal-difference group completion of a commutative monoid: elements are pairs (positive,
// negative) with Combine adding components with the monoid, Invert swapping them, and Identity the
// pair of monoid identities. Embed sends a monoid element to (a, 0). Map applies a monoid
// homomorphism into an abelian group to a formal difference, f(a) * f(b)^-1, which is the
// factorization required by the universal property and is a group homomorphism.
//
// A pair stands for its class, so the group laws hold up to AreEquivalent and not up to the equality of
// tuples: a - a is the pair (a, a), which is the identity's class and not its pair. Two pairs (a, b) and
// (c, d) are in one class when a + d + k = c + b + k for some k of the monoid.
/// <summary>The Grothendieck group of formal differences of a commutative monoid.</summary>
/// <typeparam name="TMonoid">The commutative monoid witness.</typeparam>
/// <typeparam name="TElement">The monoid's element type.</typeparam>
public readonly struct GrothendieckGroup<TMonoid, TElement>
    : IGrothendieckGroup<TMonoid>, IAbelianGroup<(TElement Positive, TElement Negative)>
    where TMonoid : struct, ICommutativeMonoid<TElement>
    where TElement : notnull
{
    /// <inheritdoc/>
    public static (TElement Positive, TElement Negative) Identity =>
        (TMonoid.Identity, TMonoid.Identity);

    /// <inheritdoc/>
    public static (TElement Positive, TElement Negative) Combine(
        (TElement Positive, TElement Negative) left,
        (TElement Positive, TElement Negative) right) =>
        (TMonoid.Combine(left.Positive, right.Positive), TMonoid.Combine(left.Negative, right.Negative));

    /// <inheritdoc/>
    public static (TElement Positive, TElement Negative) Invert((TElement Positive, TElement Negative) value) =>
        (value.Negative, value.Positive);

    /// <summary>Embeds a monoid element as the formal difference a - 0.</summary>
    /// <param name="value">The monoid element.</param>
    /// <returns>The embedded formal difference.</returns>
    public static (TElement Positive, TElement Negative) Embed(TElement value) =>
        (value, TMonoid.Identity);

    /// <summary>Says whether two formal differences are the same element of the group.</summary>
    /// <param name="left">One formal difference, a - b.</param>
    /// <param name="right">The other formal difference, c - d.</param>
    /// <param name="summands">
    /// The elements k to try in a + d + k = c + b + k. A cancellative monoid, such as addition, needs none; for another one
    /// the answer is certain when they include an element that absorbs, or are the whole monoid.
    /// </param>
    /// <returns>True when the equation holds without a summand or with one of those given.</returns>
    public static bool AreEquivalent(
        (TElement Positive, TElement Negative) left,
        (TElement Positive, TElement Negative) right,
        params ReadOnlySpan<TElement> summands)
    {
        var equality = EqualityComparer<TElement>.Default;
        var (first, second) = (TMonoid.Combine(left.Positive, right.Negative), TMonoid.Combine(right.Positive, left.Negative));

        if (equality.Equals(first, second))
        {
            return true;
        }

        foreach (var summand in summands)
        {
            if (equality.Equals(TMonoid.Combine(first, summand), TMonoid.Combine(second, summand)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Factors a monoid homomorphism through the completion: (a, b) maps to f(a) - f(b).
    /// </summary>
    /// <typeparam name="TTarget">The target abelian group element type.</typeparam>
    /// <typeparam name="TGroup">The target abelian group witness.</typeparam>
    /// <param name="value">The formal difference.</param>
    /// <param name="homomorphism">The monoid homomorphism into the target group.</param>
    /// <returns>The image in the target group.</returns>
    public static TTarget Map<TTarget, TGroup>(
        (TElement Positive, TElement Negative) value,
        Func<TElement, TTarget> homomorphism)
        where TGroup : struct, IAbelianGroup<TTarget>
        where TTarget : notnull
    {
        ArgumentNullException.ThrowIfNull(homomorphism);
        return TGroup.Combine(
            homomorphism(value.Positive),
            TGroup.Invert(homomorphism(value.Negative)));
    }
}
