namespace DSAExperimentation.Operations.Semirings.Rings;

// Integers do not divide evenly, so their quotient is the one that division with a remainder gives, and what it leaves over
// is dropped. So (a / b)·b is a only when nothing was left, and no law that takes a quotient for the exact one holds here.
// (a·b) / b is a all the same, because then nothing is left.
//
// A type of fixed size refuses a result that does not fit. Two sides of a law can then differ in whether they have a value,
// and where both have one it is the same.
//
// Subtracting is adding the opposite. A type of fixed size refuses the opposite of its smallest value, so it refuses to
// subtract that value too, even where the difference would fit.
/// <summary>The four operations over integers, or over any ring that divides with a remainder.</summary>
/// <typeparam name="TRing">The ring and its division with a remainder.</typeparam>
/// <typeparam name="Element">The type of the numbers.</typeparam>
public readonly struct IntegerArithmetic<TRing, Element> : ILawfulArithmetic<Element>, ISemiring<Element>
    where TRing : struct, IEuclideanRing<Element>
{
    /// <inheritdoc/>
    public static Element Zero => TRing.Identity;

    /// <inheritdoc/>
    public static Element One => TRing.One;

    /// <inheritdoc/>
    public static Element FromInteger(long value) => RingInteger.Of<TRing, Element>(value);

    /// <inheritdoc/>
    public static Element Add(Element left, Element right) => TRing.Combine(left, right);

    /// <inheritdoc/>
    public static Element Subtract(Element left, Element right) => TRing.Combine(left, TRing.Invert(right));

    /// <inheritdoc/>
    public static Element Multiply(Element left, Element right) => TRing.Multiply(left, right);

    /// <summary>Divides and drops the remainder.</summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by, not 0.</param>
    /// <returns>The quotient, cut off as the ring does it: towards 0 for C#'s integers.</returns>
    public static Element Divide(Element dividend, Element divisor) => TRing.DivideWithRemainder(dividend, divisor).Quotient;

    /// <summary>Every law holds exactly but the one that needs an exact quotient.</summary>
    /// <param name="law">The law.</param>
    /// <returns>0, or <see langword="null"/> for that law.</returns>
    public static double? ErrorOf(ArithmeticLaw law) => law == ArithmeticLaw.QuotientIsExact ? null : 0;
}
