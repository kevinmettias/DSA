using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Operations.Semirings.Rings;

// C#'s own signed integer types as a ring that never answers wrongly: a result the type cannot hold is refused, as
// CheckedMinPlus refuses one. The laws therefore hold wherever both sides return. Over BigInteger nothing is refused.
//
// An unsigned type is left out by the constraint. Hardly any of its values has an opposite, so it is no ring.
/// <summary>The arithmetic of a signed integer type, with every result exact or refused.</summary>
/// <typeparam name="Integer">A signed integer type.</typeparam>
public readonly struct CheckedInteger<Integer> : IEuclideanRing<Integer>, ITotalOrder<Integer>
    where Integer : IBinaryInteger<Integer>, ISignedNumber<Integer>
{
    /// <summary>0.</summary>
    public static Integer Identity => Integer.Zero;

    /// <summary>1.</summary>
    public static Integer One => Integer.One;

    /// <inheritdoc/>
    /// <exception cref="OverflowException">The type cannot hold the sum.</exception>
    public static Integer Combine(Integer left, Integer right) => checked(left + right);

    /// <inheritdoc/>
    /// <exception cref="OverflowException">The type cannot hold the opposite, which happens for its smallest value.</exception>
    public static Integer Invert(Integer value) => checked(-value);

    /// <inheritdoc/>
    /// <exception cref="OverflowException">The type cannot hold the product.</exception>
    public static Integer Multiply(Integer left, Integer right) => checked(left * right);

    // The smallest value divided by −1 is the one quotient that does not fit. The narrow types give a wrong number for it
    // without a word and the wide ones throw, so dividing by −1 is done as the negation it is.
    /// <inheritdoc/>
    /// <exception cref="OverflowException">The type cannot hold the quotient.</exception>
    public static (Integer Quotient, Integer Remainder) DivideWithRemainder(Integer dividend, Integer divisor) =>
        divisor == Integer.NegativeOne ? (Invert(dividend), Integer.Zero) : Integer.DivRem(dividend, divisor);

    /// <inheritdoc/>
    public static bool LessThanOrEqual(Integer left, Integer right) => left <= right;
}
