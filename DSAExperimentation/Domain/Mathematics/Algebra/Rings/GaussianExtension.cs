namespace DSAExperimentation.Domain.Mathematics.Algebra.Rings;

// The pairs a + bi over a commutative ring, with i·i = −1: the complex numbers over the real ones, the Gaussian integers
// over the whole ones. Over a field without a square root of −1 it is again a field; otherwise it has divisors of zero.
/// <summary>A commutative ring with a square root of −1 adjoined.</summary>
/// <typeparam name="TElement">The elements of the ring.</typeparam>
/// <typeparam name="TRing">The ring.</typeparam>
public readonly struct GaussianExtension<TElement, TRing> : ICommutativeRing<(TElement Real, TElement Imaginary)>
    where TRing : struct, ICommutativeRing<TElement>
{
    /// <inheritdoc/>
    public static (TElement Real, TElement Imaginary) Identity => (TRing.Identity, TRing.Identity);

    /// <inheritdoc/>
    public static (TElement Real, TElement Imaginary) One => (TRing.One, TRing.Identity);

    /// <inheritdoc/>
    public static (TElement Real, TElement Imaginary) Combine(
        (TElement Real, TElement Imaginary) left, (TElement Real, TElement Imaginary) right) =>
        (TRing.Combine(left.Real, right.Real), TRing.Combine(left.Imaginary, right.Imaginary));

    /// <inheritdoc/>
    public static (TElement Real, TElement Imaginary) Invert((TElement Real, TElement Imaginary) value) =>
        (TRing.Invert(value.Real), TRing.Invert(value.Imaginary));

    /// <inheritdoc/>
    public static (TElement Real, TElement Imaginary) Multiply(
        (TElement Real, TElement Imaginary) left, (TElement Real, TElement Imaginary) right) =>
        (TRing.Combine(TRing.Multiply(left.Real, right.Real), TRing.Invert(TRing.Multiply(left.Imaginary, right.Imaginary))),
            TRing.Combine(TRing.Multiply(left.Real, right.Imaginary), TRing.Multiply(left.Imaginary, right.Real)));
}
