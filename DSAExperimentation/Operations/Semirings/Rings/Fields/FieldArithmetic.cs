namespace DSAExperimentation.Operations.Semirings.Rings.Fields;

// In a field dividing undoes multiplying, so the quotient is the product with the inverse and is exact.
/// <summary>The four operations over a field, such as the fractions.</summary>
/// <typeparam name="TField">The field.</typeparam>
/// <typeparam name="Element">The type of the numbers.</typeparam>
public readonly struct FieldArithmetic<TField, Element> : ILawfulArithmetic<Element>, ISemiring<Element>
    where TField : struct, IField<Element>
{
    /// <inheritdoc/>
    public static Element Zero => TField.Identity;

    /// <inheritdoc/>
    public static Element One => TField.One;

    /// <inheritdoc/>
    public static Element FromInteger(long value) => RingInteger.Of<TField, Element>(value);

    /// <inheritdoc/>
    public static Element Add(Element left, Element right) => TField.Combine(left, right);

    /// <inheritdoc/>
    public static Element Subtract(Element left, Element right) => TField.Combine(left, TField.Invert(right));

    /// <inheritdoc/>
    public static Element Multiply(Element left, Element right) => TField.Multiply(left, right);

    /// <summary>Multiplies by the inverse of the divisor.</summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by, not 0.</param>
    /// <returns>The number whose product with the divisor is the dividend.</returns>
    public static Element Divide(Element dividend, Element divisor) => TField.Multiply(dividend, TField.MultiplicativeInverse(divisor));

    /// <summary>Every law holds exactly in a field.</summary>
    /// <param name="law">The law.</param>
    /// <returns>0.</returns>
    public static double? ErrorOf(ArithmeticLaw law) => 0;
}
