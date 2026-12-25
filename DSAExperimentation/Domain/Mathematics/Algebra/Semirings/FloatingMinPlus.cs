using System.Numerics;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The floating realization of the tropical semiring (program D; the ledger's G6, option (b)): the same
// choose-the-minimum, extend-by-addition semiring as MinPlus, over an IEEE 754 type, with positive
// infinity as its zero. IEEE addition already keeps infinity absorbing - +∞ plus any finite value is +∞
// - so Multiply is plain addition and needs no test, and unreachability has exactly one value: a sum past
// the type's maximum rounds to +∞, which is Zero. MinPlus takes integers only: over a floating type its
// MaxValue zero would stand beside a second, reachable infinity.
//
// Numeric domain: finite values and +∞. NaN is the caller's precondition violation, unchecked: it
// propagates through both operations, so with it among the values the laws fail; -∞ is refused (below).
// Over the domain the laws hold up to rounding - floating addition is not associative in
// its last bits - and exactly where every sum is exact (small integers, dyadic fractions), as the law
// tests use. Both distributive laws hold exactly even so, since rounding never changes the order of two sums. A finite sum that overflows upward is read as unreachable, the floating form of MinPlus'
// saturation; CheckedMinPlus is the integer realization that refuses one instead.
//
// Closed under Multiply (the review of cc92615f, its numeric-contract correction): a finite sum that
// overflows downward - two large negative operands, -1e308 extended by -1e308 - would be -∞, which the
// domain excludes, so Multiply refuses it with OverflowException, as CheckedMinPlus refuses an
// unrepresentable integer sum. Before the refusal the sum escaped the domain, and extending it by the
// zero gave NaN. The cost is one test of the sum per extension; an -∞ operand, already outside the
// domain, is refused the same way, and NaN stays the caller's precondition.
//
// Extending adds, so its size is the sum of the sizes: a path is off by at most γ·Σ|w| over its edges, and where long
// edges cancel that is much more than its length would suggest. The size of a choice is the larger of the two.
/// <summary>The min-plus semiring over an IEEE 754 type: Add is the minimum, Multiply addition, Zero positive infinity.</summary>
/// <typeparam name="Element">A floating-point type whose positive infinity stands for an unreachable distance.</typeparam>
public readonly struct FloatingMinPlus<Element> : ISelectiveSemiring<Element>
    where Element : IFloatingPointIeee754<Element>
{
    private const string DownwardOverflowMessage =
        "The sum of these distances overflows downward to negative infinity, which the min-plus domain excludes.";

    /// <summary>Positive infinity, standing for an unreachable distance.</summary>
    public static Element Zero => Element.PositiveInfinity;

    /// <summary>Zero: the length of the empty path.</summary>
    public static Element One => Element.Zero;

    /// <summary>0: choosing gives back one of the two distances.</summary>
    public static double AddRoundoff => 0;

    /// <summary>The rounding of one addition.</summary>
    public static double MultiplyRoundoff => RoundingError.Unit<Element>();

    /// <summary>The smaller of two distances.</summary>
    /// <param name="left">One distance.</param>
    /// <param name="right">The other distance.</param>
    /// <returns>The smaller.</returns>
    public static Element Add(Element left, Element right) => Element.Min(left, right);

    /// <summary>The sum of two distances: <see cref="Zero"/> when either is unreachable or the sum overflows upward.</summary>
    /// <param name="left">The distance extended.</param>
    /// <param name="right">The distance it is extended by.</param>
    /// <returns>The sum, rounded; positive infinity when either distance is unreachable.</returns>
    /// <exception cref="OverflowException">The sum overflows downward to negative infinity, outside the domain.</exception>
    public static Element Multiply(Element left, Element right)
    {
        var sum = left + right;

        if (Element.IsNegativeInfinity(sum))
        {
            throw new OverflowException(DownwardOverflowMessage);
        }

        return sum;
    }
}
