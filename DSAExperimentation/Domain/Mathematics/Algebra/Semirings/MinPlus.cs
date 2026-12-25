using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The tropical semiring: choosing is the minimum and extending is addition, so a closure over it is
// shortest paths. Zero is Element.MaxValue, standing for an unreachable distance, and Multiply saturates
// there: extending an unreachable distance, or a sum that would overflow the type, stays unreachable
// rather than wrapping into a value that reads as a real (very wrong) distance.
//
// Numeric domain: the semiring laws hold exactly over non-negative values, saturation included - a
// sum that passes the maximum stays there whichever way it is grouped - with one blur: a true distance
// equal to the maximum reads as unreachable. Negative operands are accepted, and the laws hold while
// no partial sum leaves the type, but not at its edges: for M the maximum, (M - 1) extended by 10
// saturates to M and stays M when extended by -10, while (M - 1) extended by (10 extended by -10) is
// M - 1, so associativity fails. A sum that passes the minimum also saturates to M, so a very short
// path reads as unreachable. Both are pinned by SemiringLawTests as the stated limit, not as a law.
//
// The integer constraint stands for a law and not for an operation the code uses: it is the one constraint C#
// has that rules rounding out. Over a floating type the sum would round, so extending would no longer be
// associative, and one past the maximum would become infinity, a second value for unreachable beside Zero.
// FloatingMinPlus is the realization for those types, with infinity as its zero (the ledger's G6, option (b)).
/// <summary>The min-plus semiring: Add is the minimum, Multiply is addition saturating at the type's maximum.</summary>
/// <typeparam name="Element">An integer type whose maximum value stands for an unreachable distance.</typeparam>
public readonly struct MinPlus<Element> : ISelectiveSemiring<Element>
    where Element : IBinaryInteger<Element>, IMinMaxValue<Element>
{
    /// <summary>The type's maximum value, standing for an unreachable distance.</summary>
    public static Element Zero => Element.MaxValue;

    /// <summary>Zero: the length of the empty path.</summary>
    public static Element One => Element.Zero;

    /// <summary>0: extending is exact.</summary>
    public static double MultiplyRoundoff => 0;

    /// <summary>The smaller of two distances.</summary>
    /// <param name="left">One distance.</param>
    /// <param name="right">The other distance.</param>
    /// <returns>The smaller.</returns>
    public static Element Add(Element left, Element right) => Element.Min(left, right);

    /// <summary>The sum of two distances, or <see cref="Zero"/> when either is unreachable or the sum overflows.</summary>
    /// <param name="left">The distance extended.</param>
    /// <param name="right">The distance it is extended by.</param>
    /// <returns>The sum, saturated at <see cref="Zero"/>.</returns>
    public static Element Multiply(Element left, Element right)
    {
        if (left == Element.MaxValue || right == Element.MaxValue)
        {
            return Element.MaxValue;
        }

        // checked() takes effect for types with a checked addition operator (int, long); a sum past the
        // type's range - two large negative edges as readily as two large positive ones - is no path.
        try
        {
            return checked(left + right);
        }
        catch (OverflowException)
        {
            return Element.MaxValue;
        }
    }
}
