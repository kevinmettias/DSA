using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Operations.Semirings.Rings.Polynomials;

// The polynomial ring F[x] over a field witness as an ICommutativeRing: additive identity Zero,
// additive Combine, Invert negation, multiplicative One and Multiply convolution. The polynomial ring
// is commutative because the coefficient field is, and no field inversion is claimed because x has
// no polynomial inverse.
/// <summary>The commutative ring of univariate polynomials over a field witness.</summary>
/// <typeparam name="TField">The coefficient field witness.</typeparam>
public readonly struct PolynomialRing<TField> : ICommutativeRing<Polynomial<TField>>
    where TField : struct, IField<long>
{
    /// <inheritdoc/>
    public static Polynomial<TField> Identity => Polynomial<TField>.Zero;

    /// <inheritdoc/>
    public static Polynomial<TField> One => Polynomial<TField>.One;

    /// <inheritdoc/>
    public static Polynomial<TField> Combine(Polynomial<TField> left, Polynomial<TField> right) =>
        Polynomial<TField>.Add(left, right);

    /// <inheritdoc/>
    public static Polynomial<TField> Invert(Polynomial<TField> value) => Polynomial<TField>.Negate(value);

    /// <inheritdoc/>
    public static Polynomial<TField> Multiply(Polynomial<TField> left, Polynomial<TField> right) =>
        Polynomial<TField>.Multiply(left, right);
}
