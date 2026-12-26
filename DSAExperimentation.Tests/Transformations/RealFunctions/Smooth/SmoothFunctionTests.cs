using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Smooth;

// What ISmoothFunction promises: a function stated once gives its value and every derivative.
public sealed class SmoothFunctionTests
{
    private const int Formulas = 200;
    private const int Seed = 2026;

    // Two ways to the derivative of a formula: the formula over dual numbers, and the formula of the derivative. Whole
    // numbers all the way, so nothing rounds, and the second derivatives agree in the same way.
    [Fact]
    public void DerivativeIn_OfAFormula_IsTheFormulaOfItsDerivative()
    {
        var random = new Random(Seed);

        for (var formula = 0; formula < Formulas; formula++)
        {
            var expression = ArithmeticFormulas.Draw(random, random.Next(8), withQuotients: false);
            var function = new SmoothFormula(expression);

            for (var variable = 0; variable < 3; variable++)
            {
                var written = Differentiation.Of(expression, variable);

                Assert.Equal(new SmoothFormula(written).ValueAt(2, -3, 1), function.DerivativeIn(variable).ValueAt(2, -3, 1));
                Assert.Equal(
                    new SmoothFormula(Differentiation.Of(written, 1)).ValueAt(2, -3, 1),
                    function.DerivativeIn(variable).DerivativeIn(1).ValueAt(2, -3, 1));
            }
        }
    }

    // The order of two derivatives does not matter.
    [Fact]
    public void DerivativeIn_TwoVariables_IsTheSameInEitherOrder()
    {
        var function = default(Spiral);

        Assert.Equal(
            function.DerivativeIn(0).DerivativeIn(1).ValueAt(0.7, 1.3), function.DerivativeIn(1).DerivativeIn(0).ValueAt(0.7, 1.3), 14);
        Assert.NotEqual(function.DerivativeIn(0).ValueAt(0.7, 1.3), function.DerivativeIn(1).ValueAt(0.7, 1.3), 3);
    }

    [Fact]
    public void SmoothSum_AddsValuesAndDerivatives()
    {
        var sum = new SmoothSum<Spiral, SmoothFormula>(default, SmoothFormula.Variable(1));

        Assert.Equal(default(Spiral).ValueAt(0.7, 1.3) + 1.3, sum.ValueAt(0.7, 1.3));
        Assert.Equal(default(Spiral).DerivativeIn(0).ValueAt(0.7, 1.3), sum.DerivativeIn(0).ValueAt(0.7, 1.3));
        Assert.Equal(default(Spiral).DerivativeIn(1).ValueAt(0.7, 1.3) + 1, sum.DerivativeIn(1).ValueAt(0.7, 1.3));
    }

    [Fact]
    public void DerivativeIn_AVariableThatIsNotThere_IsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SmoothFormula.Constant(1).DerivativeIn(1).ValueAt(3));
        Assert.Throws<ArgumentOutOfRangeException>(() => SmoothFormula.Constant(1).DerivativeIn(-1).ValueAt(3));
    }

    // e^(x·y)·sin(x + y²).
    private readonly struct Spiral : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> =>
            TNumber.Exp(point[0] * point[1]) * TNumber.Sin(point[0] + (point[1] * point[1]));
    }
}
