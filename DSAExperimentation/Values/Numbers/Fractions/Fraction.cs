using DSAExperimentation.Domain.Mathematics.Relation;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Values.Numbers.Integers;

namespace DSAExperimentation.Values.Numbers.Fractions;

// The fractions of any integers: all it takes is a ring that divides with a remainder, for the lowest terms, and an order,
// for the sign. Rational is the version written over BigInteger, and the tests hold this one to it.
//
// A fraction is kept in lowest terms with a positive denominator, so equal numbers have equal parts. The denominator is
// stored less one: the default value of the type is then 0/1 and not 0/0.
//
// Numeric domain: over integers of a fixed size, an answer whose lowest terms do not fit is refused, as CheckedInteger
// refuses one, and the laws hold wherever both sides return. Factors that two numbers share are taken out before they are
// multiplied (Knuth, The Art of Computer Programming, volume 2, 4.5.1). So a product is refused only when it does not fit itself, and a sum when it or
// the numerator it is reduced from does not. Comparing never leaves the type.
/// <summary>A fraction of two integers, in lowest terms.</summary>
/// <typeparam name="TInteger">The integers' arithmetic and order.</typeparam>
/// <typeparam name="Integer">The integer type.</typeparam>
public readonly record struct Fraction<TInteger, Integer> : IField<Fraction<TInteger, Integer>>, IComparable<Fraction<TInteger, Integer>>
    where TInteger : struct, IEuclideanRing<Integer>, ITotalOrder<Integer>
{
    /// <summary>The quotient of two integers.</summary>
    /// <param name="numerator">The dividend.</param>
    /// <param name="denominator">The divisor, not 0.</param>
    /// <exception cref="DivideByZeroException">The denominator is 0.</exception>
    /// <exception cref="OverflowException">The integer type cannot hold the lowest terms.</exception>
    public Fraction(Integer numerator, Integer denominator)
    {
        if (IsZero(denominator))
        {
            throw new DivideByZeroException("A fraction needs a denominator other than 0.");
        }

        var shared = SharedFactor(numerator, denominator);
        Numerator = Quotient(numerator, shared);
        DenominatorLessOne = LessOne(Quotient(denominator, shared));
    }

    /// <summary>The numerator in lowest terms, which carries the sign.</summary>
    public Integer Numerator { get; private init; }

    /// <summary>The denominator in lowest terms, which is positive.</summary>
    public Integer Denominator => TInteger.Combine(DenominatorLessOne, TInteger.One);

    private Integer DenominatorLessOne { get; init; }

    /// <summary>The additive identity, 0.</summary>
    public static Fraction<TInteger, Integer> Identity => InLowestTerms(TInteger.Identity, TInteger.One);

    /// <summary>The multiplicative identity, 1.</summary>
    public static Fraction<TInteger, Integer> One => InLowestTerms(TInteger.One, TInteger.One);

    // With g the shared factor of the denominators, only g can still share a factor with the new numerator.
    /// <inheritdoc/>
    public static Fraction<TInteger, Integer> Combine(Fraction<TInteger, Integer> left, Fraction<TInteger, Integer> right)
    {
        var shared = SharedFactor(left.Denominator, right.Denominator);
        var leftPart = Quotient(left.Denominator, shared);
        var numerator = TInteger.Combine(
            TInteger.Multiply(left.Numerator, Quotient(right.Denominator, shared)),
            TInteger.Multiply(right.Numerator, leftPart));
        var reduced = SharedFactor(numerator, shared);

        return InLowestTerms(Quotient(numerator, reduced), TInteger.Multiply(leftPart, Quotient(right.Denominator, reduced)));
    }

    /// <inheritdoc/>
    public static Fraction<TInteger, Integer> Invert(Fraction<TInteger, Integer> value) =>
        value with { Numerator = TInteger.Invert(value.Numerator) };

    // Each numerator can share a factor only with the other fraction's denominator.
    /// <inheritdoc/>
    public static Fraction<TInteger, Integer> Multiply(Fraction<TInteger, Integer> left, Fraction<TInteger, Integer> right)
    {
        var first = SharedFactor(left.Numerator, right.Denominator);
        var second = SharedFactor(right.Numerator, left.Denominator);

        return InLowestTerms(
            TInteger.Multiply(Quotient(left.Numerator, first), Quotient(right.Numerator, second)),
            TInteger.Multiply(Quotient(left.Denominator, second), Quotient(right.Denominator, first)));
    }

    /// <summary>The number that multiplies a nonzero number to 1.</summary>
    /// <param name="value">A number other than 0.</param>
    /// <returns>Its reciprocal.</returns>
    /// <exception cref="DivideByZeroException">The number is 0.</exception>
    /// <exception cref="OverflowException">The integer type cannot hold the reciprocal.</exception>
    public static Fraction<TInteger, Integer> MultiplicativeInverse(Fraction<TInteger, Integer> value) =>
        new(value.Denominator, value.Numerator);

    // By whole parts first, and then by the reciprocals of what is left, which turns the question round. Each step takes
    // Euclid's step on both fractions, so it ends, and no number is ever multiplied. Multiplying across could leave the type.
    /// <inheritdoc/>
    public int CompareTo(Fraction<TInteger, Integer> other)
    {
        var (left, leftUnit) = (Numerator, Denominator);
        var (right, rightUnit) = (other.Numerator, other.Denominator);

        while (true)
        {
            var (leftWhole, leftRest) = DivideDown(left, leftUnit);
            var (rightWhole, rightRest) = DivideDown(right, rightUnit);

            if (!EqualityComparer<Integer>.Default.Equals(leftWhole, rightWhole))
            {
                return TInteger.LessThanOrEqual(leftWhole, rightWhole) ? -1 : 1;
            }

            if (IsZero(leftRest) || IsZero(rightRest))
            {
                return (IsZero(leftRest) ? 0 : 1) - (IsZero(rightRest) ? 0 : 1);
            }

            (left, leftUnit, right, rightUnit) = (rightUnit, rightRest, leftUnit, leftRest);
        }
    }

    /// <inheritdoc/>
    public override string ToString() => IsZero(DenominatorLessOne) ? $"{Numerator}" : $"{Numerator}/{Denominator}";

    private static Fraction<TInteger, Integer> InLowestTerms(Integer numerator, Integer denominator) =>
        new() { Numerator = numerator, DenominatorLessOne = LessOne(denominator) };

    // The greatest common divisor with the sign of the denominator, so that dividing by it leaves the denominator positive.
    // Its opposite always fits: the only number without one is the smallest, which divides no positive number of the type.
    private static Integer SharedFactor(Integer numerator, Integer denominator)
    {
        var shared = EuclideanAlgorithm.GreatestCommonDivisor<TInteger, Integer>(numerator, denominator);

        return IsNegative(shared) == IsNegative(denominator) ? shared : TInteger.Invert(shared);
    }

    // The whole part rounded down and what is left over it, which is at least 0. The divisor is positive.
    private static (Integer Whole, Integer Left) DivideDown(Integer dividend, Integer divisor)
    {
        var (whole, rest) = TInteger.DivideWithRemainder(dividend, divisor);

        return IsNegative(rest) ? (LessOne(whole), TInteger.Combine(rest, divisor)) : (whole, rest);
    }

    private static Integer Quotient(Integer dividend, Integer divisor) => TInteger.DivideWithRemainder(dividend, divisor).Quotient;

    private static Integer LessOne(Integer value) => TInteger.Combine(value, TInteger.Invert(TInteger.One));

    private static bool IsZero(Integer value) => EqualityComparer<Integer>.Default.Equals(value, TInteger.Identity);

    private static bool IsNegative(Integer value) => !TInteger.LessThanOrEqual(TInteger.Identity, value);
}
