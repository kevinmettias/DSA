namespace DSAExperimentation.Operations.Semirings.Rings;

// Euclid's algorithm over any ring that divides with a remainder. GreatestCommonDivisor is the version for C#'s own integer
// types, with their operators written out and an answer that is never negative. A ring need not have an order, and in one
// that has, the answer may be the one number whose opposite does not fit, so this version leaves the sign to the caller.
/// <summary>Greatest common divisors in any ring that divides with a remainder.</summary>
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

    // Bézout's identity, found: each remainder is a multiple of the first element plus a multiple of the second, and the
    // next remainder's multiples follow from those of the two before it. Over the integers they stay small, at most b ∕ g
    // and a ∕ g, so they fit wherever the elements do.
    /// <summary>Finds a greatest common divisor, and what to multiply the two elements by so that they add up to it.</summary>
    /// <typeparam name="TRing">The ring the elements are divided in.</typeparam>
    /// <typeparam name="Element">The ring's value type.</typeparam>
    /// <param name="first">One element.</param>
    /// <param name="second">The other element.</param>
    /// <returns>A greatest common divisor d, of either sign, and s and t with s · first + t · second = d.</returns>
    public static (Element Divisor, Element First, Element Second) WithCoefficients<TRing, Element>(Element first, Element second)
        where TRing : struct, IEuclideanRing<Element>
    {
        var (firstOfDivisor, firstOfRest) = (TRing.One, TRing.Identity);
        var (secondOfDivisor, secondOfRest) = (TRing.Identity, TRing.One);

        while (!EqualityComparer<Element>.Default.Equals(second, TRing.Identity))
        {
            var (quotient, remainder) = TRing.DivideWithRemainder(first, second);
            (first, second) = (second, remainder);
            (firstOfDivisor, firstOfRest) = (firstOfRest, WithoutMultiple(firstOfDivisor, quotient, firstOfRest));
            (secondOfDivisor, secondOfRest) = (secondOfRest, WithoutMultiple(secondOfDivisor, quotient, secondOfRest));
        }

        return (first, firstOfDivisor, secondOfDivisor);

        static Element WithoutMultiple(Element value, Element times, Element other) =>
            TRing.Combine(value, TRing.Invert(TRing.Multiply(times, other)));
    }
}
