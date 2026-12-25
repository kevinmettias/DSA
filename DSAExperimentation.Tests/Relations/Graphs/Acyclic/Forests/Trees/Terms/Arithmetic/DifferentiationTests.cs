using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.DualNumbers;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

using BigFraction = Fraction<CheckedInteger<BigInteger>, BigInteger>;

// Two ways to a derivative that have nothing in common but the formula: the derivative as a formula, evaluated, and the
// formula itself, evaluated over dual numbers.
public sealed class DifferentiationTests
{
    private const int Formulas = 500;
    private const int Seed = 2026;

    // Small integers, sums and products: every number on the way is a whole one below 2^53, so nothing rounds.
    [Fact]
    public void Of_APolynomial_IsTheDerivativeOfTheDualNumbers()
    {
        var random = new Random(Seed);
        for (var formula = 0; formula < Formulas; formula++)
        {
            var expression = ArithmeticFormulas.Draw(random, random.Next(9), withQuotients: false);
            for (var input = 0; input < 3; input++)
            {
                Assert.Equal(DualDerivative(expression, input, [2, -3, 1]), Derivative(expression, input, [2, -3, 1]));
            }
        }
    }

    // Quotients round, and the two ways round differently. A formula that divides by 0 at this point has no derivative there.
    [Fact]
    public void Of_AFormulaWithQuotients_IsTheDerivativeOfTheDualNumbersUpToRounding()
    {
        var random = new Random(Seed);
        var compared = 0;
        for (var formula = 0; formula < Formulas; formula++)
        {
            var expression = ArithmeticFormulas.Draw(random, random.Next(7), withQuotients: true);
            var exact = ExactDerivative(expression, 0);
            if (exact is not { } value)
            {
                continue;
            }

            var tolerance = 1e-9 * Math.Max(1, Math.Abs(value));
            Assert.Equal(value, Derivative(expression, 0, [2.5, -3, 1.25]), tolerance);
            Assert.Equal(value, DualDerivative(expression, 0, [2.5, -3, 1.25]), tolerance);
            compared++;
        }

        Assert.InRange(compared, Formulas / 2, Formulas);
    }

    // d(x³ / y) by x is 3x² / y, and by y it is −x³ / y².
    [Fact]
    public void Of_AKnownFormula_GivesTheKnownDerivatives()
    {
        var (x, y) = (ArithmeticFormulas.X, ArithmeticFormulas.Y);
        var formula = x * x * x / y;
        var point = new Evaluation<FieldArithmetic<BigFraction, BigFraction>, BigFraction>([new(2, 3), new(5, 1)]);

        Assert.Equal((ArithmeticFormulas.Number(3) * x * x / y).Fold(point), Differentiation.Of(formula, 0).Fold(point));
        Assert.Equal((ArithmeticFormulas.Number(-1) * x * x * x / (y * y)).Fold(point), Differentiation.Of(formula, 1).Fold(point));
        Assert.Equal(BigFraction.Identity, Differentiation.Of(formula, 2).Fold(point));
    }

    private static double Derivative(ArithmeticExpression expression, int input, double[] point) =>
        Differentiation.Of(expression, input).Fold(new Evaluation<FloatingPlusTimes<double>, double>(point));

    private static double DualDerivative(ArithmeticExpression expression, int input, double[] point) => expression
        .Fold(new Evaluation<DualNumber, DualNumber>([.. point.Select((value, index) => new DualNumber(value, index == input ? 1 : 0))]))
        .Infinitesimal;

    // The derivative at the same point over fractions, or none where the formula divides by 0.
    private static double? ExactDerivative(ArithmeticExpression expression, int input)
    {
        try
        {
            var value = Differentiation.Of(expression, input)
                .Fold(new Evaluation<FieldArithmetic<BigFraction, BigFraction>, BigFraction>([new(5, 2), new(-3, 1), new(5, 4)]));
            return (double)value.Numerator / (double)value.Denominator;
        }
        catch (DivideByZeroException)
        {
            return null;
        }
    }
}
