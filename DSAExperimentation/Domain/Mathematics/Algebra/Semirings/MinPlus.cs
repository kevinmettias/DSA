using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Semirings;

// The tropical semiring: choosing is the minimum and extending is addition, so a closure over it is
// shortest paths. Zero is Element.MaxValue, standing for an unreachable distance, and Multiply saturates
// there: extending an unreachable distance, or a sum that would overflow the type, stays unreachable
// rather than wrapping into a value that reads as a real (very wrong) distance.
/// <summary>The min-plus semiring: Add is the minimum, Multiply is addition saturating at the type's maximum.</summary>
/// <typeparam name="Element">A numeric type whose maximum value stands for an unreachable distance.</typeparam>
public readonly struct MinPlus<Element> : ISelectiveSemiring<Element>
    where Element : INumber<Element>, IMinMaxValue<Element>
{
    /// <summary>The type's maximum value, standing for an unreachable distance.</summary>
    public static Element Zero => Element.MaxValue;

    /// <summary>Zero: the length of the empty path.</summary>
    public static Element One => Element.Zero;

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
