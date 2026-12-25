using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.ExtendedReal;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The exact realization of the tropical semiring (program D; the ledger's G6, option (c)): choose the
// minimum, extend by addition, over the affinely extended integers, whose +∞ is a value of its own
// rather than a number reserved from the type. So every finite value is a real distance - the type's
// maximum included, which MinPlus and CheckedMinPlus both keep for "unreachable" - and +∞, Zero, is the
// one unreachable value. The element is wider than the number (a value and an end flag), so what it
// costs against MinPlus waits for measurement (deferred by the owner's ruling).
//
// Numeric domain: every value, -∞ included. Extending by +∞ gives +∞ whatever the other operand, -∞
// too - the convention (convex analysis' upper addition) that keeps Zero annihilating; extending a
// finite value or -∞ by -∞ gives -∞, the distance of a vertex behind a negative cycle, for an algorithm
// that marks one (the Floyd-Warshall closure does not; it leaves a negative diagonal). A finite sum is
// checked: past either end of the number type it throws OverflowException rather than wrapping, so every
// value Multiply returns is exact, and the laws hold wherever both sides return. Over BigInteger no sum
// is refused, and the laws hold everywhere.
//
// It is not an ICancellativeSemiring: every finite distance extended by -∞ is -∞, so two different ones become equal.
/// <summary>The min-plus semiring over the affinely extended integers: exact finite distances, with +∞ as Zero.</summary>
/// <typeparam name="TNumber">The integer type of the finite distances; none of its values is reserved.</typeparam>
public readonly struct ExtendedMinPlus<TNumber> : ISelectiveSemiring<AffinelyExtendedReal<TNumber>>, ISemiring<AffinelyExtendedReal<TNumber>>
    where TNumber : IBinaryInteger<TNumber>
{
    /// <summary>Positive infinity: no path.</summary>
    public static AffinelyExtendedReal<TNumber> Zero => AffinelyExtendedReal<TNumber>.PositiveInfinity;

    /// <summary>Zero: the length of the empty path.</summary>
    public static AffinelyExtendedReal<TNumber> One => new(TNumber.Zero);

    /// <summary>The smaller of two distances.</summary>
    /// <param name="left">One distance.</param>
    /// <param name="right">The other distance.</param>
    /// <returns>The smaller, -∞ below and +∞ above every finite distance.</returns>
    public static AffinelyExtendedReal<TNumber> Add(
        AffinelyExtendedReal<TNumber> left, AffinelyExtendedReal<TNumber> right)
        => left.CompareTo(right) <= 0 ? left : right;

    /// <summary>The sum of two distances: +∞ when either is +∞, else -∞ when either is -∞.</summary>
    /// <param name="left">The distance extended.</param>
    /// <param name="right">The distance it is extended by.</param>
    /// <returns>The exact sum.</returns>
    /// <exception cref="OverflowException">Both distances are finite and their sum passes either end of the type.</exception>
    public static AffinelyExtendedReal<TNumber> Multiply(
        AffinelyExtendedReal<TNumber> left, AffinelyExtendedReal<TNumber> right)
    {
        if (left == Zero || right == Zero)
        {
            return Zero;
        }

        if (left.TryGetFinite(out var leftValue) && right.TryGetFinite(out var rightValue))
        {
            return new(checked(leftValue + rightValue));
        }

        return AffinelyExtendedReal<TNumber>.NegativeInfinity;
    }
}
