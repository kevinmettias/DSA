using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

using BigFraction = Fraction<CheckedInteger<BigInteger>, BigInteger>;

public sealed class StackProgramTests
{
    private const int Formulas = 500;
    private const int Seed = 2026;

    // (1 + 2) · (10 − x)
    [Fact]
    public void Of_AFormula_PutsEachOperationAfterItsParts()
    {
        var program = StackProgram.Of(
            (ArithmeticFormulas.Number(1) + ArithmeticFormulas.Number(2)) * (ArithmeticFormulas.Number(10) - ArithmeticFormulas.X));

        Assert.Equal(
            [
                new(ArithmeticOperation.Constant, 1), new(ArithmeticOperation.Constant, 2), new(ArithmeticOperation.Add),
                new(ArithmeticOperation.Constant, 10), new(ArithmeticOperation.Input), new(ArithmeticOperation.Subtract),
                new(ArithmeticOperation.Multiply),
            ],
            program.Instructions.AsEnumerable());
        Assert.Equal(3, program.Height);
        Assert.Equal(18, program.Run<IntegerArithmetic<CheckedInteger<int>, int>, int>([4]));
    }

    // The same operations on the same numbers in the same order, so the two agree to the last bit over doubles too.
    [Fact]
    public void Run_ARandomFormula_AgreesWithTheEvaluation()
    {
        var random = new Random(Seed);
        for (var formula = 0; formula < Formulas; formula++)
        {
            var expression = ArithmeticFormulas.Draw(random, random.Next(12), withQuotients: true);
            var program = StackProgram.Of(expression);

            AssertAgrees<FloatingPlusTimes<double>, double>(expression, program, [0.1, -2.5, 7]);
            AssertAgrees<IntegerArithmetic<CheckedInteger<long>, long>, long>(expression, program, [3, -5, 11]);
            AssertAgrees<FieldArithmetic<BigFraction, BigFraction>, BigFraction>(expression, program, [new(1, 3), new(-5, 2), new(7, 1)]);
        }
    }

    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 100_001)]
    public void Of_AFormulaAsDeepAsItIsLarge_CompilesAndRuns(bool isLeft, int height)
    {
        const int Sums = 100_000;
        var expression = ArithmeticFormulas.Chain(Sums, isLeft);
        var program = StackProgram.Of(expression);

        Assert.Equal((2 * Sums) + 1, program.Instructions.Length);
        Assert.Equal(height, program.Height);
        Assert.Equal(Sums + 5, program.Run<IntegerArithmetic<CheckedInteger<int>, int>, int>([5]));
        Assert.Equal(Sums + 5, expression.Fold(new Evaluation<IntegerArithmetic<CheckedInteger<int>, int>, int>([5])));
    }

    // Where one refuses a quotient by 0 or a number that does not fit, so does the other.
    private static void AssertAgrees<TArithmetic, Element>(ArithmeticExpression expression, StackProgram program, Element[] inputs)
        where TArithmetic : struct, IArithmetic<Element>
    {
        Element expected;
        try
        {
            expected = expression.Fold(new Evaluation<TArithmetic, Element>(inputs));
        }
        catch (ArithmeticException refusal)
        {
            Assert.Throws(refusal.GetType(), () => { program.Run<TArithmetic, Element>(inputs); });
            return;
        }

        Assert.Equal(expected, program.Run<TArithmetic, Element>(inputs));
    }
}
