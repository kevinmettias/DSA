namespace DSAExperimentation.Operations.Semirings;

// What a formula asks of the numbers it is evaluated over: the four operations, and a number for each integer. It promises
// no law beyond those of ISemiringOperations, because kinds of numbers differ in the laws they keep. A witness that keeps
// the laws of a semiring claims them beside this contract, exactly (ISemiring) or up to rounding (IRoundedSemiring).
//
// What a quotient is differs too, and each witness says it: exact for fractions, cut off towards 0 for integers, rounded
// for floating-point numbers.
/// <summary>The four operations of arithmetic, and the integers written in it.</summary>
/// <typeparam name="Element">The type of the numbers.</typeparam>
public interface IArithmetic<Element> : ISemiringOperations<Element>
{
    /// <summary>The number that stands for an integer.</summary>
    /// <param name="value">The integer.</param>
    /// <returns>1 added to itself that many times, or the opposite of that for a negative integer.</returns>
    static abstract Element FromInteger(long value);

    /// <summary>Takes one number from another.</summary>
    /// <param name="left">The number to subtract from.</param>
    /// <param name="right">The number to subtract.</param>
    /// <returns>The difference.</returns>
    static abstract Element Subtract(Element left, Element right);

    /// <summary>Divides one number by another.</summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by.</param>
    /// <returns>The quotient, as the witness defines it.</returns>
    static abstract Element Divide(Element dividend, Element divisor);
}
