using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Representations;

/// <summary>A two-component complex qubit vector.</summary>
/// <param name="First">The first amplitude.</param>
/// <param name="Second">The second amplitude.</param>
public readonly record struct ComplexVector(Complex First, Complex Second);

/// <summary>The two-dimensional complex Hilbert vector space C².</summary>
public readonly struct QubitVectorSpace : IVectorSpace<ComplexVector, Complex>
{
    /// <inheritdoc/>
    public static ComplexVector Identity => new(Complex.Zero, Complex.Zero);

    /// <inheritdoc/>
    public static ComplexVector Combine(ComplexVector left, ComplexVector right) =>
        new(left.First + right.First, left.Second + right.Second);

    /// <inheritdoc/>
    public static ComplexVector Invert(ComplexVector value) => new(-value.First, -value.Second);

    /// <inheritdoc/>
    public static ComplexVector Scale(ComplexVector value, Complex scalar) =>
        new(value.First * scalar, value.Second * scalar);
}
