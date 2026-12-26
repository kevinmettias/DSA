using System.Runtime.InteropServices;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Transformations.RealFunctions.Smooth;

// A formula already says nothing about the numbers it is worked out on, so it is a smooth function as it stands. Its
// derivative can be had in two ways: the formula over dual numbers, and Differentiation, which writes down another formula.
/// <summary>A formula as a smooth function of its inputs.</summary>
/// <param name="Expression">The formula.</param>
public sealed record SmoothFormula(ArithmeticExpression Expression) : ISmoothFunction
{
    /// <summary>Reads a formula as a smooth function.</summary>
    /// <param name="expression">The formula.</param>
    public static implicit operator SmoothFormula(ArithmeticExpression expression) => new(expression);

    /// <summary>The function that gives back one of its variables.</summary>
    /// <param name="index">The variable, counted from 0.</param>
    /// <returns>The function.</returns>
    public static SmoothFormula Variable(int index) => new(new ArithmeticExpression.Variable(index));

    /// <summary>The function that has one value everywhere.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The function.</returns>
    public static SmoothFormula Constant(long value) => new(new ArithmeticExpression.Constant(value));

    /// <inheritdoc/>
    public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
        where TNumber : struct, ISmoothNumber<TNumber> =>
        Expression.Fold(new Evaluation<TNumber, TNumber>(ImmutableCollectionsMarshal.AsImmutableArray(point.ToArray())));
}
