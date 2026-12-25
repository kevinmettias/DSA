using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

/// <summary>Reads a formula as its value over one kind of numbers.</summary>
/// <typeparam name="TArithmetic">The operations on the numbers.</typeparam>
/// <typeparam name="Element">The type of the numbers.</typeparam>
/// <param name="inputs">The value of each input, by its position.</param>
public sealed class Evaluation<TArithmetic, Element>(IReadOnlyList<Element> inputs) : ArithmeticExpression.IReading<Element>
    where TArithmetic : struct, IArithmetic<Element>
{
    /// <inheritdoc/>
    public Element Variable(int index) => inputs[index];

    /// <inheritdoc/>
    public Element Constant(long value) => TArithmetic.FromInteger(value);

    /// <inheritdoc/>
    public Element Sum(Element left, Element right) => TArithmetic.Add(left, right);

    /// <inheritdoc/>
    public Element Difference(Element left, Element right) => TArithmetic.Subtract(left, right);

    /// <inheritdoc/>
    public Element Product(Element left, Element right) => TArithmetic.Multiply(left, right);

    /// <inheritdoc/>
    public Element Quotient(Element left, Element right) => TArithmetic.Divide(left, right);
}
