namespace DSAExperimentation.Operations.Rings;

// Euclid's algorithm over any ring that divides with a remainder. GreatestCommonDivisor is the version for C#'s own integer
// types, with their operators written out and an answer that is never negative. A ring need not have an order, and in one
// that has, the answer may be the one number whose opposite does not fit, so this version leaves the sign to the caller.
/// <summary>The greatest common divisor in any ring that divides with a remainder.</summary>
public static class EuclideanAlgorithm
{
    /// <summary>Finds an element that divides both and that every common divisor divides.</summary>
    /// <typeparam name="TRing">The ring the elements are divided in.</typeparam>
    /// <typeparam name="Element">The ring's value type.</typeparam>
    /// <param name="first">One element.</param>
    /// <param name="second">The other element.</param>
    /// <returns>A greatest common divisor, of either sign; the other element when one is 0, and 0 when both are.</returns>
    public static Element GreatestCommonDivisor<TRing, Element>(Element first, Element second)
        where TRing : struct, IEuclideanRing<Element>
    {
        while (!EqualityComparer<Element>.Default.Equals(second, TRing.Identity))
        {
            (first, second) = (second, TRing.DivideWithRemainder(first, second).Remainder);
        }

        return first;
    }
}
