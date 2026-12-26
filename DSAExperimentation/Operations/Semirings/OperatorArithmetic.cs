using System.Numerics;

namespace DSAExperimentation.Operations.Semirings;

// The arithmetic a .NET number type is written with, for a computation that asks for a witness. It claims no law: what
// the type keeps is the type's to say, and FloatingPlusTimes, FieldArithmetic and IntegerArithmetic are the witnesses that
// do say it. System.Numerics.Complex has none of its own.
/// <summary>The four operations that a number type's own operators do.</summary>
/// <typeparam name="Element">The number type.</typeparam>
public readonly struct OperatorArithmetic<Element> : IArithmetic<Element>
    where Element : INumberBase<Element>
{
    /// <inheritdoc/>
    public static Element Zero => Element.Zero;

    /// <inheritdoc/>
    public static Element One => Element.One;

    /// <inheritdoc/>
    public static Element FromInteger(long value) => Element.CreateTruncating(value);

    /// <inheritdoc/>
    public static Element Add(Element left, Element right) => left + right;

    /// <inheritdoc/>
    public static Element Subtract(Element left, Element right) => left - right;

    /// <inheritdoc/>
    public static Element Multiply(Element left, Element right) => left * right;

    /// <inheritdoc/>
    public static Element Divide(Element dividend, Element divisor) => dividend / divisor;
}
