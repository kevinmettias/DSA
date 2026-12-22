using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// A commutative ring's multiplication as a commutative monoid witness. MultiplicativeMonoid already
// re-presents Multiply and One as a monoid over IRing; this refinement adds the commutative law a
// commutative ring's multiplication satisfies, so a consumer needing combine-in-either-order (a
// prefix-only structure, a commutative fold) reads a commutative ring's product the way it reads
// Addition. The integers are the case with no inverse: their product is a commutative monoid, not a
// group, exactly as Multiplication<Element> already states.
/// <summary>A commutative ring's multiplication, re-presented as a commutative monoid.</summary>
/// <typeparam name="TRing">The commutative ring whose multiplication this monoid exposes.</typeparam>
/// <typeparam name="TElement">The ring's value type.</typeparam>
public readonly struct MultiplicativeCommutativeMonoid<TRing, TElement> : ICommutativeMonoid<TElement>
    where TRing : struct, ICommutativeRing<TElement>
{
    /// <summary>One, the ring's multiplicative identity.</summary>
    public static TElement Identity => TRing.One;

    /// <summary>The product of two elements.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>Their product.</returns>
    public static TElement Combine(TElement left, TElement right) => TRing.Multiply(left, right);
}
