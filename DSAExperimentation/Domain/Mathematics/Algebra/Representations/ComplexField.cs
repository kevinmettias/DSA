using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>The complex number field as a scalar witness for qubit vector spaces.</summary>
public readonly struct ComplexField : DSAExperimentation.Domain.Mathematics.Algebra.Rings.IField<Complex>
{
    /// <inheritdoc/>
    public static Complex Identity => Complex.Zero;

    /// <inheritdoc/>
    public static Complex One => Complex.One;

    /// <inheritdoc/>
    public static Complex Combine(Complex left, Complex right) => left + right;

    /// <inheritdoc/>
    public static Complex Invert(Complex value) => -value;

    /// <inheritdoc/>
    public static Complex Multiply(Complex left, Complex right) => left * right;

    /// <inheritdoc/>
    public static Complex MultiplicativeInverse(Complex value)
    {
        if (value == Complex.Zero)
        {
            throw new DivideByZeroException("Zero has no multiplicative inverse.");
        }

        return Complex.Reciprocal(value);
    }
}
