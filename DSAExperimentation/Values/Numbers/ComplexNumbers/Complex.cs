using System.Numerics;
using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Values.Numbers.ComplexNumbers;

// The complex numbers C = R[i] with i^2 = -1, written as a pair of doubles. This is DSA's own type, built rather than
// taken from System.Numerics so the library's algebra operations are the ones callers use.
//
// The laws hold up to rounding, so it claims the rounded semiring and not a field, whose laws are exact. The size of a
// number is its modulus, the size of a sum the sum of the two moduli, and the size of a product their product. A sum is
// off by at most one unit of roundoff. A product, which rounds four products and two sums, is off by at most √5 units
// (Brent, Percival and Zimmermann, Error bounds on complex floating-point multiplication, 2007). The bound is on the
// modulus: one of the two parts alone can lose every digit.
//
// Numeric domain: finite parts whose products neither overflow nor fall below about 1e-308.
/// <summary>A complex number with real and imaginary double components.</summary>
/// <param name="Real">The real part.</param>
/// <param name="Imaginary">The imaginary part.</param>
public readonly record struct Complex(double Real, double Imaginary) :
    IRoundedSemiring<Complex>,
    IAdditionOperators<Complex, Complex, Complex>, ISubtractionOperators<Complex, Complex, Complex>, IUnaryNegationOperators<Complex, Complex>,
    IMultiplyOperators<Complex, Complex, Complex>, IDivisionOperators<Complex, Complex, Complex>,
    IAdditiveIdentity<Complex, Complex>, IMultiplicativeIdentity<Complex, Complex>
{
    // The square of the bound on a product's error, in units of roundoff.
    private const double ProductRoundoffSquared = 5.0;

    /// <summary>The additive identity, 0 + 0i.</summary>
    public static Complex Zero => new(0.0, 0.0);

    /// <summary>The multiplicative identity, 1 + 0i.</summary>
    public static Complex One => new(1.0, 0.0);

    /// <inheritdoc/>
    static Complex IAdditiveIdentity<Complex, Complex>.AdditiveIdentity => Zero;

    /// <inheritdoc/>
    static Complex IMultiplicativeIdentity<Complex, Complex>.MultiplicativeIdentity => One;

    /// <summary>The imaginary unit, 0 + 1i, whose square is -1.</summary>
    public static Complex ImaginaryOne => new(0.0, 1.0);

    /// <summary>The squared magnitude, a^2 + b^2.</summary>
    public double SquaredMagnitude => (Real * Real) + (Imaginary * Imaginary);

    /// <summary>The modulus |a + bi|.</summary>
    public double Magnitude => Math.Sqrt(SquaredMagnitude);

    /// <summary>The rounding of one sum, relative to the sum of the moduli.</summary>
    public static double AddRoundoff => RoundingError.Unit<double>();

    /// <summary>The rounding of one product, relative to the product of the moduli.</summary>
    public static double MultiplyRoundoff => Math.Sqrt(ProductRoundoffSquared) * RoundingError.Unit<double>();

    /// <summary>Adds two complex numbers.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>The componentwise sum.</returns>
    public static Complex Add(Complex left, Complex right) => left + right;

    /// <summary>Multiplies two complex numbers, i^2 = -1.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>Their product.</returns>
    public static Complex Multiply(Complex left, Complex right) => left * right;

    /// <summary>Finds the multiplicative inverse of a nonzero complex number.</summary>
    /// <param name="value">A nonzero complex number.</param>
    /// <returns>The value that multiplies it to one.</returns>
    /// <exception cref="DivideByZeroException"><paramref name="value"/> is zero.</exception>
    public static Complex MultiplicativeInverse(Complex value)
    {
        if (value.Real == 0.0 && value.Imaginary == 0.0)
        {
            throw new DivideByZeroException("Zero has no multiplicative inverse.");
        }

        return Reciprocal(value);
    }

    /// <summary>The complex conjugate, a - bi for a + bi.</summary>
    /// <param name="value">The value to conjugate.</param>
    /// <returns>Its conjugate.</returns>
    public static Complex Conjugate(Complex value) => new(value.Real, -value.Imaginary);

    /// <summary>The multiplicative inverse, (a - bi) / (a^2 + b^2).</summary>
    /// <param name="value">A nonzero value.</param>
    /// <returns>Its reciprocal.</returns>
    public static Complex Reciprocal(Complex value)
    {
        var scale = value.SquaredMagnitude;
        return new Complex(value.Real / scale, -value.Imaginary / scale);
    }

    /// <summary>The modulus |a + bi|.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Its Euclidean norm.</returns>
    public static double Abs(Complex value) => value.Magnitude;

    /// <summary>Converts a real number to the complex number with that real part and zero imaginary part.</summary>
    /// <param name="value">The real value.</param>
    /// <returns>The complex value value + 0i.</returns>
    public static implicit operator Complex(double value) => new(value, 0.0);

    /// <summary>Adds two complex numbers.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>The componentwise sum.</returns>
    public static Complex operator +(Complex left, Complex right) =>
        new(left.Real + right.Real, left.Imaginary + right.Imaginary);

    /// <summary>Subtracts one complex number from another.</summary>
    /// <param name="left">The minuend.</param>
    /// <param name="right">The subtrahend.</param>
    /// <returns>The componentwise difference.</returns>
    public static Complex operator -(Complex left, Complex right) =>
        new(left.Real - right.Real, left.Imaginary - right.Imaginary);

    /// <summary>Negates a complex number.</summary>
    /// <param name="value">The value to negate.</param>
    /// <returns>The additive inverse.</returns>
    public static Complex operator -(Complex value) => new(-value.Real, -value.Imaginary);

    /// <summary>Multiplies two complex numbers.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>The product a*c - b*d + (a*d + b*c)i.</returns>
    public static Complex operator *(Complex left, Complex right) =>
        new(
            (left.Real * right.Real) - (left.Imaginary * right.Imaginary),
            (left.Real * right.Imaginary) + (left.Imaginary * right.Real));

    /// <summary>Divides one complex number by another.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor.</param>
    /// <returns>The quotient.</returns>
    public static Complex operator /(Complex left, Complex right) => left * Reciprocal(right);

    /// <summary>Divides a complex number by a real scalar.</summary>
    /// <param name="value">The dividend.</param>
    /// <param name="scalar">The real divisor.</param>
    /// <returns>The quotient.</returns>
    public static Complex operator /(Complex value, double scalar) =>
        new(value.Real / scalar, value.Imaginary / scalar);

    /// <summary>Scales a complex number by a real scalar.</summary>
    /// <param name="scalar">The real scale factor.</param>
    /// <param name="value">The value to scale.</param>
    /// <returns>The scaled value.</returns>
    public static Complex operator *(double scalar, Complex value) => new(scalar * value.Real, scalar * value.Imaginary);

    /// <summary>Scales a complex number by a real scalar.</summary>
    /// <param name="value">The value to scale.</param>
    /// <param name="scalar">The real scale factor.</param>
    /// <returns>The scaled value.</returns>
    public static Complex operator *(Complex value, double scalar) => scalar * value;
}
