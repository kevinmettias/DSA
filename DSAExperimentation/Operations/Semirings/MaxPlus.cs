using System.Numerics;

namespace DSAExperimentation.Operations.Semirings;

// The semiring of longest paths: choosing is the maximum and extending is addition. It is MinPlus with the order turned
// round, and Zero, "no way", is therefore the type's minimum.
//
// The two ends of the type are not alike here. A sum below the minimum is a way so bad that no other loses to it, and reads
// as no way at all, as a sum past the maximum does in MinPlus. A sum above the maximum is the best way there is, and to call
// that no way would turn the answer round, so it is refused. The laws hold wherever nothing is refused and no sum falls
// below the minimum: a sum that did stays there, though a later step might have brought it back.
//
// The type must have negative numbers. In one without them the minimum is 0, and then "no way" and "the empty way" are one value.
/// <summary>The max-plus semiring: Add is the maximum, Multiply is addition; the longest path.</summary>
/// <typeparam name="Element">An integer type with negative numbers, whose minimum stands for "no way".</typeparam>
public readonly struct MaxPlus<Element> : ISelectiveSemiring<Element>, ICancellativeSemiring<Element>
    where Element : IBinaryInteger<Element>, ISignedNumber<Element>, IMinMaxValue<Element>
{
    /// <summary>The type's minimum, standing for "no way".</summary>
    public static Element Zero => Element.MinValue;

    /// <summary>Zero: the length of the empty path.</summary>
    public static Element One => Element.Zero;

    /// <summary>The larger of two lengths.</summary>
    /// <param name="left">One length.</param>
    /// <param name="right">The other length.</param>
    /// <returns>The larger.</returns>
    public static Element Add(Element left, Element right) => Element.Max(left, right);

    /// <summary>The sum of two lengths, or <see cref="Zero"/> when either is "no way" or the sum falls below the type's minimum.</summary>
    /// <param name="left">The length extended.</param>
    /// <param name="right">The length it is extended by.</param>
    /// <returns>The sum.</returns>
    /// <exception cref="OverflowException">The sum is above the type's maximum.</exception>
    public static Element Multiply(Element left, Element right)
    {
        if (left == Element.MinValue || right == Element.MinValue)
        {
            return Element.MinValue;
        }

        try
        {
            return checked(left + right);
        }
        catch (OverflowException) when (Element.IsNegative(left))
        {
            return Element.MinValue;
        }
    }
}
