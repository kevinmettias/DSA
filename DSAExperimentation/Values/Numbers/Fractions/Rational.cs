using System.Numerics;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Values.Numbers.Fractions;

// The fractions of whole numbers, kept in lowest terms with a positive denominator, so equal numbers have equal parts.
// The denominator is stored less one: the default value of the type is then 0/1 and not 0/0.
/// <summary>A rational number, computed with exactly.</summary>
public readonly record struct Rational :
    IField<Rational>, IComparable<Rational>, IComparisonOperators<Rational, Rational, bool>,
    IAdditionOperators<Rational, Rational, Rational>, ISubtractionOperators<Rational, Rational, Rational>, IUnaryNegationOperators<Rational, Rational>,
    IMultiplyOperators<Rational, Rational, Rational>, IDivisionOperators<Rational, Rational, Rational>,
    IAdditiveIdentity<Rational, Rational>, IMultiplicativeIdentity<Rational, Rational>
{
    private readonly BigInteger _denominatorLessOne;

    /// <summary>The quotient of two whole numbers.</summary>
    /// <param name="numerator">The dividend.</param>
    /// <param name="denominator">The divisor, not 0.</param>
    /// <exception cref="DivideByZeroException">The denominator is 0.</exception>
    public Rational(BigInteger numerator, BigInteger denominator)
    {
        if (denominator.IsZero)
        {
            throw new DivideByZeroException("A fraction needs a denominator other than 0.");
        }

        var shared = BigInteger.GreatestCommonDivisor(numerator, denominator) * denominator.Sign;
        Numerator = numerator / shared;
        _denominatorLessOne = (denominator / shared) - BigInteger.One;
    }

    /// <summary>The numerator in lowest terms, which carries the sign.</summary>
    public BigInteger Numerator { get; }

    /// <summary>The denominator in lowest terms, which is positive.</summary>
    public BigInteger Denominator => _denominatorLessOne + BigInteger.One;

    /// <summary>−1, 0 or 1.</summary>
    public int Sign => Numerator.Sign;

    /// <summary>The additive identity, 0.</summary>
    public static Rational Identity => default;

    /// <summary>The multiplicative identity, 1.</summary>
    public static Rational One => new(BigInteger.One, BigInteger.One);

    /// <inheritdoc/>
    static Rational IAdditiveIdentity<Rational, Rational>.AdditiveIdentity => Identity;

    /// <inheritdoc/>
    static Rational IMultiplicativeIdentity<Rational, Rational>.MultiplicativeIdentity => One;

    /// <inheritdoc/>
    public static Rational Combine(Rational left, Rational right) => left + right;

    /// <inheritdoc/>
    public static Rational Invert(Rational value) => -value;

    /// <inheritdoc/>
    public static Rational Multiply(Rational left, Rational right) => left * right;

    /// <summary>The number that multiplies a nonzero number to 1.</summary>
    /// <param name="value">A number other than 0.</param>
    /// <returns>Its reciprocal.</returns>
    /// <exception cref="DivideByZeroException">The number is 0.</exception>
    public static Rational MultiplicativeInverse(Rational value) => new(value.Denominator, value.Numerator);

    /// <summary>The rational number equal to a whole one.</summary>
    /// <param name="value">The whole number.</param>
    /// <returns>value/1.</returns>
    public static implicit operator Rational(long value) => new(value, BigInteger.One);

    /// <summary>Adds two numbers.</summary>
    /// <param name="left">One summand.</param>
    /// <param name="right">The other summand.</param>
    /// <returns>The sum.</returns>
    public static Rational operator +(Rational left, Rational right) =>
        new((left.Numerator * right.Denominator) + (right.Numerator * left.Denominator), left.Denominator * right.Denominator);

    /// <summary>Subtracts one number from another.</summary>
    /// <param name="left">The minuend.</param>
    /// <param name="right">The subtrahend.</param>
    /// <returns>The difference.</returns>
    public static Rational operator -(Rational left, Rational right) => left + -right;

    /// <summary>Negates a number.</summary>
    /// <param name="value">The number.</param>
    /// <returns>Its negative.</returns>
    public static Rational operator -(Rational value) => new(-value.Numerator, value.Denominator);

    /// <summary>Multiplies two numbers.</summary>
    /// <param name="left">One factor.</param>
    /// <param name="right">The other factor.</param>
    /// <returns>The product.</returns>
    public static Rational operator *(Rational left, Rational right) =>
        new(left.Numerator * right.Numerator, left.Denominator * right.Denominator);

    /// <summary>Divides one number by another.</summary>
    /// <param name="left">The dividend.</param>
    /// <param name="right">The divisor, not 0.</param>
    /// <returns>The quotient.</returns>
    public static Rational operator /(Rational left, Rational right) => left * MultiplicativeInverse(right);

    /// <summary>Says whether one number is less than another.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>True when left &lt; right.</returns>
    public static bool operator <(Rational left, Rational right) => left.CompareTo(right) < 0;

    /// <summary>Says whether one number is greater than another.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>True when left &gt; right.</returns>
    public static bool operator >(Rational left, Rational right) => left.CompareTo(right) > 0;

    /// <summary>Says whether one number is at most another.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>True when left ≤ right.</returns>
    public static bool operator <=(Rational left, Rational right) => left.CompareTo(right) <= 0;

    /// <summary>Says whether one number is at least another.</summary>
    /// <param name="left">One number.</param>
    /// <param name="right">The other number.</param>
    /// <returns>True when left ≥ right.</returns>
    public static bool operator >=(Rational left, Rational right) => left.CompareTo(right) >= 0;

    /// <inheritdoc/>
    public int CompareTo(Rational other) => (Numerator * other.Denominator).CompareTo(other.Numerator * Denominator);

    /// <inheritdoc/>
    public override string ToString() => Denominator.IsOne ? $"{Numerator}" : $"{Numerator}/{Denominator}";
}
