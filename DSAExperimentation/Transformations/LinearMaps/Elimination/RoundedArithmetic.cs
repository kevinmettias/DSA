using System.Numerics;

namespace DSAExperimentation.Transformations.LinearMaps.Elimination;

// A sum that should be 0 is only small here, and IsZero does not say so: it knows the number 0 and nothing near it. How
// small counts as 0 depends on how large the matrix's entries were, and that is for the pivot rule to decide.
//
// Whole numbers fit the constraint and are not meant: their division drops a remainder.
/// <summary>Elimination in floating-point numbers, one rounding to each operation.</summary>
/// <typeparam name="Element">A floating-point type, or one made of floating-point parts such as a complex number.</typeparam>
public readonly struct RoundedArithmetic<Element> : IEliminationArithmetic<Element>
    where Element : INumberBase<Element>
{
    /// <inheritdoc/>
    public static Element Zero => Element.Zero;

    /// <inheritdoc/>
    public static Element One => Element.One;

    /// <inheritdoc/>
    public static bool IsZero(Element value) => value == Element.Zero;

    /// <inheritdoc/>
    public static Element DivisorFrom(Element pivot) => pivot;

    /// <inheritdoc/>
    public static Element Divide(Element value, Element divisor) => value / divisor;

    /// <inheritdoc/>
    public static Element TakeAway(Element value, Element times, Element other) => value - (times * other);
}
