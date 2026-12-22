using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// A field's multiplication as an abelian group witness over the nonzero elements. A field's nonzero
// elements form an abelian group under Multiply, with One as identity and MultiplicativeInverse as the
// inverse; the additive zero has no multiplicative inverse, so it lies outside this group's carrier.
// As PrimeField states its own domain, this witness's Invert is defined for every nonzero element and
// not for zero. It is the multiplicative refinement of MultiplicativeCommutativeMonoid, adding only the
// inverse; a Fenwick tree or PrefixSums over a field's multiplication reads it exactly as it reads an
// additive abelian group.
/// <summary>A field's nonzero elements, re-presented as an abelian group under multiplication.</summary>
/// <typeparam name="TField">The field whose multiplicative group this witness exposes.</typeparam>
/// <typeparam name="TElement">The field's value type.</typeparam>
public readonly struct MultiplicativeGroup<TField, TElement> : IAbelianGroup<TElement>
    where TField : struct, IField<TElement>
{
    /// <summary>One, the field's multiplicative identity.</summary>
    public static TElement Identity => TField.One;

    /// <summary>The product of two nonzero elements.</summary>
    /// <param name="left">The first factor.</param>
    /// <param name="right">The second factor.</param>
    /// <returns>Their product.</returns>
    public static TElement Combine(TElement left, TElement right) => TField.Multiply(left, right);

    /// <summary>The multiplicative inverse of a nonzero element.</summary>
    /// <param name="value">A nonzero element.</param>
    /// <returns>The value that multiplies it to One.</returns>
    public static TElement Invert(TElement value) => TField.MultiplicativeInverse(value);
}
