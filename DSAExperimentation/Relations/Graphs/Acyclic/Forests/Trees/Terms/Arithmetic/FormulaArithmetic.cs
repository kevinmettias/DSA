using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// The numbers of this arithmetic are formulas. A computation that asks for a witness runs on them as it runs on numbers, and
// what comes out is what it does: which operations on which inputs, with every loop and every call taken out. That is the
// computation specialized for whatever it was run with, and StraightLineProgram puts it into an order to run in.
//
// A computation that looks at its numbers cannot be read like this, because a formula has no size. One that only adds,
// subtracts, multiplies and divides can.
//
// The neutral elements are left out as the formulas are made: a + 0, a - 0, a · 1 and a / 1 are a. Nothing else is
// simplified, because every other law fails for some kind of numbers, and ArithmeticRewriter asks which.
/// <summary>The four operations on formulas: each gives the formula that says it.</summary>
public readonly struct FormulaArithmetic : IArithmetic<ArithmeticExpression>
{
    /// <inheritdoc/>
    public static ArithmeticExpression Zero { get; } = new ArithmeticExpression.Constant(0);

    /// <inheritdoc/>
    public static ArithmeticExpression One { get; } = new ArithmeticExpression.Constant(1);

    /// <inheritdoc/>
    public static ArithmeticExpression FromInteger(long value) => new ArithmeticExpression.Constant(value);

    /// <inheritdoc/>
    public static ArithmeticExpression Add(ArithmeticExpression left, ArithmeticExpression right) =>
        IsConstant(left, 0) ? right : IsConstant(right, 0) ? left : left + right;

    /// <inheritdoc/>
    public static ArithmeticExpression Subtract(ArithmeticExpression left, ArithmeticExpression right) =>
        IsConstant(right, 0) ? left : left - right;

    /// <inheritdoc/>
    public static ArithmeticExpression Multiply(ArithmeticExpression left, ArithmeticExpression right) =>
        IsConstant(left, 1) ? right : IsConstant(right, 1) ? left : left * right;

    /// <inheritdoc/>
    public static ArithmeticExpression Divide(ArithmeticExpression dividend, ArithmeticExpression divisor) =>
        IsConstant(divisor, 1) ? dividend : dividend / divisor;

    private static bool IsConstant(ArithmeticExpression expression, long value) =>
        expression is ArithmeticExpression.Constant constant && constant.Value == value;
}
