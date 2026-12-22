using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// The multiplicative role of a ring, as a monoid witness. IRing fixes Combine as addition and declares
// Multiply and One apart, so a ring's multiplication is not itself an IMonoid and a monoid-generic
// engine (Scan, powers, folds) cannot reach it. This adapter re-presents Multiply and One as a monoid's
// Combine and Identity, so the same engine that scans a sum scans a product; the additive group stays the
// ring's own Combine. It deliberately gives no inverse - a ring's multiplication need not be invertible -
// and no commutativity, which MultiplicativeCommutativeMonoid and MultiplicativeGroup add as their
// refinements.
/// <summary>A ring's multiplication, re-presented as a monoid with identity <c>One</c>.</summary>
/// <typeparam name="TRing">The ring whose multiplication this monoid exposes.</typeparam>
/// <typeparam name="TElement">The ring's value type.</typeparam>
public readonly struct MultiplicativeMonoid<TRing, TElement> : IMonoid<TElement>
    where TRing : struct, IRing<TElement>
{
    /// <summary>One, the ring's multiplicative identity.</summary>
    public static TElement Identity => TRing.One;

    /// <summary>The product of two elements.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>Their product.</returns>
    public static TElement Combine(TElement left, TElement right) => TRing.Multiply(left, right);
}
