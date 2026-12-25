using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Domain.Mathematics.Algebra.CStar;

/// <summary>A C*-algebra: a ring with involution and a submultiplicative norm satisfying ||a* a|| = ||a||².</summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
public interface ICStarAlgebra<TElement> : IRing<TElement>
{
    /// <summary>The involution *.</summary>
    /// <param name="value">The element.</param>
    /// <returns>The adjoint.</returns>
    static abstract TElement Adjoint(TElement value);

    /// <summary>The C*-norm.</summary>
    /// <param name="value">The element.</param>
    /// <returns>The nonnegative norm.</returns>
    static abstract double Norm(TElement value);
}

/// <summary>A finite-dimensional von Neumann algebra witness, refining the C*-algebra contract.</summary>
/// <typeparam name="TElement">The algebra element type.</typeparam>
public interface IVonNeumannAlgebra<TElement> : ICStarAlgebra<TElement>;

// C*-algebra witnesses: the complex numbers C (1-dimensional) and the pointwise algebra C² with
// sup norm (a finite-dimensional commutative von Neumann algebra). The C*-identity ||a* a|| =
// ||a||², involution laws and adjoint anti-homomorphism are checked on complex samples; general
// operator algebras and infinite-dimensional von Neumann algebras remain modeled.
/// <summary>The complex numbers as a C*-algebra with conjugation and modulus.</summary>
public readonly struct ComplexNumbersCStar : ICStarAlgebra<Complex>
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
    public static Complex Adjoint(Complex value) => Complex.Conjugate(value);

    /// <inheritdoc/>
    public static double Norm(Complex value) => Complex.Abs(value);
}

/// <summary>An element of the pointwise algebra C².</summary>
/// <param name="First">The first coordinate.</param>
/// <param name="Second">The second coordinate.</param>
public readonly record struct ComplexPair(Complex First, Complex Second);

/// <summary>The commutative finite-dimensional von Neumann algebra C² with sup norm.</summary>
public readonly struct ComplexPairCStar : IVonNeumannAlgebra<ComplexPair>
{
    /// <inheritdoc/>
    public static ComplexPair Identity => new(Complex.Zero, Complex.Zero);

    /// <inheritdoc/>
    public static ComplexPair One => new(Complex.One, Complex.One);

    /// <inheritdoc/>
    public static ComplexPair Combine(ComplexPair left, ComplexPair right) =>
        new(left.First + right.First, left.Second + right.Second);

    /// <inheritdoc/>
    public static ComplexPair Invert(ComplexPair value) => new(-value.First, -value.Second);

    /// <inheritdoc/>
    public static ComplexPair Multiply(ComplexPair left, ComplexPair right) =>
        new(left.First * right.First, left.Second * right.Second);

    /// <inheritdoc/>
    public static ComplexPair Adjoint(ComplexPair value) =>
        new(Complex.Conjugate(value.First), Complex.Conjugate(value.Second));

    /// <inheritdoc/>
    public static double Norm(ComplexPair value) =>
        Math.Max(Complex.Abs(value.First), Complex.Abs(value.Second));
}
