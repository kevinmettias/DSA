using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Values.Numbers.DualNumbers;

// What a function needs of its numbers for its derivatives to be had from the function itself: arithmetic, and the
// elementary functions that arithmetic does not give. A function written over this contract is written once. Over
// RealNumber it gives its value and over DualNumber its derivative as well, exactly and not from two values near by. A dual
// number over dual numbers gives the second derivative, and so on.
//
// It is for functions that are smooth where they are evaluated. The value can be read, and a function that branches on it
// has on each side the derivative of the branch taken; on the border itself that is the derivative of one side.
/// <summary>A number over which a smooth function can be evaluated together with its derivatives.</summary>
/// <typeparam name="TSelf">The type itself.</typeparam>
public interface ISmoothNumber<TSelf> : IArithmetic<TSelf>, IRoundedSemiring<TSelf>
    where TSelf : struct, ISmoothNumber<TSelf>
{
    /// <summary>Gets how many infinitesimals stand one inside the other: 0 for a plain number.</summary>
    static abstract int Depth { get; }

    /// <summary>Gets the number without its infinitesimal parts.</summary>
    double Value { get; }

    /// <summary>Reads a real number as a constant, whose derivatives are all 0.</summary>
    /// <param name="value">The real number.</param>
    static abstract implicit operator TSelf(double value);

    /// <summary>Adds two numbers.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    static virtual TSelf operator +(TSelf left, TSelf right) => TSelf.Add(left, right);

    /// <summary>Takes one number from another.</summary>
    /// <param name="left">The number to subtract from.</param>
    /// <param name="right">The number to subtract.</param>
    static virtual TSelf operator -(TSelf left, TSelf right) => TSelf.Subtract(left, right);

    /// <summary>Gives the opposite of a number.</summary>
    /// <param name="value">The number.</param>
    static virtual TSelf operator -(TSelf value) => TSelf.Subtract(TSelf.Zero, value);

    /// <summary>Multiplies two numbers.</summary>
    /// <param name="left">The first.</param>
    /// <param name="right">The second.</param>
    static virtual TSelf operator *(TSelf left, TSelf right) => TSelf.Multiply(left, right);

    /// <summary>Divides one number by another.</summary>
    /// <param name="dividend">The number to divide.</param>
    /// <param name="divisor">The number to divide by.</param>
    static virtual TSelf operator /(TSelf dividend, TSelf divisor) => TSelf.Divide(dividend, divisor);

    /// <summary>The sine of an angle in radians.</summary>
    /// <param name="angle">The angle.</param>
    /// <returns>The sine.</returns>
    static abstract TSelf Sin(TSelf angle);

    /// <summary>The cosine of an angle in radians.</summary>
    /// <param name="angle">The angle.</param>
    /// <returns>The cosine.</returns>
    static abstract TSelf Cos(TSelf angle);

    /// <summary>The exponential function.</summary>
    /// <param name="value">The exponent.</param>
    /// <returns>e to that power.</returns>
    static abstract TSelf Exp(TSelf value);

    /// <summary>The natural logarithm.</summary>
    /// <param name="value">A positive number.</param>
    /// <returns>Its logarithm.</returns>
    static abstract TSelf Log(TSelf value);

    /// <summary>The square root.</summary>
    /// <param name="value">A positive number. At 0 the root has a value and no derivative.</param>
    /// <returns>Its positive root.</returns>
    static abstract TSelf Sqrt(TSelf value);

    // The other inverse functions follow from this one: asin s = atan2(s, √(1 − s²)) and acos c = atan2(√(1 − c²), c).
    /// <summary>The angle of a point of the plane, seen from the origin.</summary>
    /// <param name="y">The second coordinate.</param>
    /// <param name="x">The first coordinate. The two must not both be 0.</param>
    /// <returns>The angle from the first axis in radians, from −π to π.</returns>
    static abstract TSelf Atan2(TSelf y, TSelf x);
}
