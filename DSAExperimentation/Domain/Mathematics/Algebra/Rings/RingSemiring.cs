using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// A ring in the semiring role, as MultiplicativeMonoid is its multiplication in the monoid role. Every
// ring is a semiring: its addition is the Add that chooses, its multiplication the Multiply that extends,
// its additive identity the Zero that annihilates and its One the empty way. IRing does not declare
// ISemiring, because the additive identity is the group's Identity and a semiring calls it Zero, so this
// adapter names the one as the other and a ring then reaches every engine written over a semiring.
//
// What the ring adds beyond a semiring - a negative for every element - no semiring engine uses, and no
// such engine should: Add that can be undone is a stronger promise than choosing between two ways. The
// adapter therefore offers nothing but the four semiring members, and a caller wanting subtraction asks
// the ring itself.
/// <summary>A ring's addition and multiplication, re-presented as a semiring.</summary>
/// <typeparam name="TRing">The ring whose two operations this semiring exposes.</typeparam>
/// <typeparam name="TElement">The ring's value type.</typeparam>
public readonly struct RingSemiring<TRing, TElement> : ISemiring<TElement>
    where TRing : struct, IRing<TElement>
{
    /// <summary>The ring's additive identity, which annihilates under multiplication.</summary>
    public static TElement Zero => TRing.Identity;

    /// <summary>One, the ring's multiplicative identity.</summary>
    public static TElement One => TRing.One;

    /// <summary>The sum of two elements.</summary>
    /// <param name="left">One element.</param>
    /// <param name="right">The other element.</param>
    /// <returns>Their sum.</returns>
    public static TElement Add(TElement left, TElement right) => TRing.Combine(left, right);

    /// <summary>The product of two elements.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>Their product.</returns>
    public static TElement Multiply(TElement left, TElement right) => TRing.Multiply(left, right);
}
