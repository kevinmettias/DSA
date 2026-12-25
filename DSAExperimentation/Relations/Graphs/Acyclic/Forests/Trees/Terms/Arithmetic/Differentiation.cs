namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

// The rules for a product and a quotient need the parts themselves beside their derivatives, so the reading gives both.
//
// The derivative is a formula and is left as the rules give it, with its zeros and ones: taking out 0·x needs a law that
// not all numbers keep. It means the derivative over numbers that divide exactly, or nearly so, as fractions and doubles
// do. Over integers it does so only for a formula without quotients, since a quotient that is cut off has no slope.
/// <summary>Reads a formula as its derivative by one of its inputs.</summary>
/// <param name="input">The position of that input.</param>
public sealed class Differentiation(int input)
    : ArithmeticExpression.IReading<(ArithmeticExpression Itself, ArithmeticExpression Derivative)>
{
    private static readonly ArithmeticExpression Zero = new ArithmeticExpression.Constant(0);
    private static readonly ArithmeticExpression One = new ArithmeticExpression.Constant(1);

    /// <summary>Differentiates a formula.</summary>
    /// <param name="expression">The formula.</param>
    /// <param name="input">The position of the input to differentiate by.</param>
    /// <returns>The derivative, which reads the same inputs.</returns>
    public static ArithmeticExpression Of(ArithmeticExpression expression, int input)
    {
        ArgumentNullException.ThrowIfNull(expression);
        return expression.Fold(new Differentiation(input)).Derivative;
    }

    /// <inheritdoc/>
    public (ArithmeticExpression Itself, ArithmeticExpression Derivative) Variable(int index) =>
        (new ArithmeticExpression.Variable(index), index == input ? One : Zero);

    /// <inheritdoc/>
    public (ArithmeticExpression Itself, ArithmeticExpression Derivative) Constant(long value) =>
        (new ArithmeticExpression.Constant(value), Zero);

    /// <inheritdoc/>
    public (ArithmeticExpression Itself, ArithmeticExpression Derivative) Sum(
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) left,
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) right) =>
        (left.Itself + right.Itself, left.Derivative + right.Derivative);

    /// <inheritdoc/>
    public (ArithmeticExpression Itself, ArithmeticExpression Derivative) Difference(
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) left,
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) right) =>
        (left.Itself - right.Itself, left.Derivative - right.Derivative);

    /// <inheritdoc/>
    public (ArithmeticExpression Itself, ArithmeticExpression Derivative) Product(
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) left,
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) right) =>
        (left.Itself * right.Itself, (left.Derivative * right.Itself) + (left.Itself * right.Derivative));

    // From (u/v)·v = u: the derivative d has d·v + (u/v)·v' = u'.
    /// <inheritdoc/>
    public (ArithmeticExpression Itself, ArithmeticExpression Derivative) Quotient(
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) left,
        (ArithmeticExpression Itself, ArithmeticExpression Derivative) right)
    {
        var quotient = left.Itself / right.Itself;
        return (quotient, (left.Derivative - (quotient * right.Derivative)) / right.Itself);
    }
}
