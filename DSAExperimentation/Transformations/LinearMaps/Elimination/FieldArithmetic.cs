using DSAExperimentation.Operations.Semirings.Rings.Fields;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

/// <summary>Elimination in any exact field, by the field's own operations.</summary>
/// <typeparam name="Element">The numbers.</typeparam>
/// <typeparam name="TField">Their field.</typeparam>
public readonly struct FieldArithmetic<Element, TField> : IEliminationArithmetic<Element>
    where TField : struct, IField<Element>
{
    /// <inheritdoc/>
    public static Element Zero => TField.Identity;

    /// <inheritdoc/>
    public static Element One => TField.One;

    /// <inheritdoc/>
    public static bool IsZero(Element value) => EqualityComparer<Element>.Default.Equals(value, TField.Identity);

    /// <inheritdoc/>
    public static Element DivisorFrom(Element pivot) => TField.MultiplicativeInverse(pivot);

    /// <inheritdoc/>
    public static Element Divide(Element value, Element divisor) => TField.Multiply(value, divisor);

    /// <inheritdoc/>
    public static Element TakeAway(Element value, Element times, Element other) =>
        TField.Combine(value, TField.Invert(TField.Multiply(times, other)));
}
