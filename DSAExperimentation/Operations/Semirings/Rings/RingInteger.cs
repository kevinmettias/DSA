using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Operations.Semirings.Rings;

// There is one way to send the integers into a ring that keeps 0, 1, sums and products: n goes to 1 added n times. In a
// ring of residues two integers can arrive at one element, and that is what counting around such a ring means.
/// <summary>The element of a ring that stands for an integer.</summary>
public static class RingInteger
{
    /// <summary>Finds the element for an integer, in a number of steps that grows with its number of digits.</summary>
    /// <typeparam name="TRing">The ring.</typeparam>
    /// <typeparam name="Element">The type of its elements.</typeparam>
    /// <param name="value">The integer.</param>
    /// <returns>1 added to itself that many times, or the opposite of that for a negative integer.</returns>
    public static Element Of<TRing, Element>(long value)
        where TRing : struct, IRing<Element>
    {
        if (value >= 0)
        {
            return RepeatedCombination.Of<TRing, Element>(TRing.One, value);
        }

        // The smallest long has no opposite in its own type, and the integer next to it has one.
        var opposite = TRing.Invert(RepeatedCombination.Of<TRing, Element>(TRing.One, -(value + 1)));
        return TRing.Combine(opposite, TRing.Invert(TRing.One));
    }
}
