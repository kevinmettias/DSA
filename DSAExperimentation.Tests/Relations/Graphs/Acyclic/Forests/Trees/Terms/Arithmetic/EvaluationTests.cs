using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

using BigFraction = Fraction<CheckedInteger<BigInteger>, BigInteger>;

// One formula over three kinds of numbers. The numbers are the only thing that changes.
public sealed class EvaluationTests
{
    // (x + 1) / 3 − y
    private static readonly ArithmeticExpression Formula =
        ((ArithmeticFormulas.X + ArithmeticFormulas.Number(1)) / ArithmeticFormulas.Number(3)) - ArithmeticFormulas.Y;

    [Fact]
    public void Fold_OverIntegers_CutsTheQuotientOff()
    {
        Assert.Equal(1, Formula.Fold(new Evaluation<IntegerArithmetic<CheckedInteger<int>, int>, int>([6, 1])));
        Assert.Equal(-3, Formula.Fold(new Evaluation<IntegerArithmetic<CheckedInteger<int>, int>, int>([-8, 1])));
    }

    [Fact]
    public void Fold_OverFractions_IsExact() => Assert.Equal(
        new BigFraction(4, 3),
        Formula.Fold(new Evaluation<FieldArithmetic<BigFraction, BigFraction>, BigFraction>([new(6, 1), BigFraction.One])));

    // The nearest double to 7/3 less 1, which is not the nearest double to 4/3.
    [Fact]
    public void Fold_OverDoubles_IsRounded() => Assert.Equal(
        (7.0 / 3.0) - 1.0,
        Formula.Fold(new Evaluation<FloatingPlusTimes<double>, double>([6, 1])));

    [Fact]
    public void Fold_AQuotientByZero_IsWhatTheNumbersMakeOfIt()
    {
        var formula = ArithmeticFormulas.Number(1) / ArithmeticFormulas.X;

        Assert.Throws<DivideByZeroException>(() => formula.Fold(new Evaluation<IntegerArithmetic<CheckedInteger<int>, int>, int>([0])));
        Assert.Throws<DivideByZeroException>(() => formula.Fold(new Evaluation<FieldArithmetic<BigFraction, BigFraction>, BigFraction>([default])));
        Assert.Equal(double.PositiveInfinity, formula.Fold(new Evaluation<FloatingPlusTimes<double>, double>([0])));
    }

    [Fact]
    public void Fold_AnIntegerThatDoesNotFit_IsRefused() => Assert.Throws<OverflowException>(() =>
        (ArithmeticFormulas.X * ArithmeticFormulas.X).Fold(new Evaluation<IntegerArithmetic<CheckedInteger<int>, int>, int>([1 << 16])));

    [Fact]
    public void Substitute_AFormulaForAnInput_ComposesTheTwo()
    {
        var composed = Formula.Substitute(0, ArithmeticFormulas.Y * ArithmeticFormulas.Y);

        Assert.Equal([1], composed.FreeNames());
        Assert.Equal((26.0 / 3.0) - 5.0, composed.Fold(new Evaluation<FloatingPlusTimes<double>, double>([double.NaN, 5])));
    }
}
