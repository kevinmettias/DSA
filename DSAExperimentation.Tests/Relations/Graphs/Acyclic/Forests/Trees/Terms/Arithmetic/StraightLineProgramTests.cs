using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Transformations.LinearMaps.Fourier;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

public sealed class StraightLineProgramTests
{
    private const int Formulas = 500;
    private const int Seed = 2026;

    // (x + y) · (x + y) and (x + y) - x have one sum between them.
    [Fact]
    public void Of_FormulasWithACommonPart_DoesItOnce()
    {
        var sum = ArithmeticFormulas.X + ArithmeticFormulas.Y;
        var program = StraightLineProgram.Of([sum * (ArithmeticFormulas.X + ArithmeticFormulas.Y), sum - ArithmeticFormulas.X]);

        Assert.Equal(
            [
                new(ArithmeticOperation.Input, 0), new(ArithmeticOperation.Input, 1), new(ArithmeticOperation.Add, 0, 1),
                new(ArithmeticOperation.Multiply, 2, 2), new(ArithmeticOperation.Subtract, 2, 0),
            ],
            program.Steps.AsEnumerable());
        Assert.Equal([3, 4], program.Results.AsEnumerable());
    }

    // The same operations on the same numbers, so the two agree to the last bit over doubles.
    [Fact]
    public void Read_RandomFormulas_GivesTheValueOfEach()
    {
        var random = new Random(Seed);
        var evaluation = new Evaluation<FloatingPlusTimes<double>, double>([0.1, -2.5, 7]);

        for (var trial = 0; trial < Formulas; trial++)
        {
            ArithmeticExpression[] formulas = [.. Enumerable.Range(0, 4).Select(_ => ArithmeticFormulas.Draw(random, random.Next(12), withQuotients: true))];
            var program = StraightLineProgram.Of(formulas);

            Assert.Equal(formulas.Select(formula => formula.Fold(evaluation)), program.Read(evaluation).AsEnumerable());
            Assert.Equal(program.Steps.Length, program.Steps.Distinct().Count());
        }
    }

    // A computation that is run on formulas says what it does, and that does the same to numbers as the computation itself.
    [Fact]
    public void FormulaArithmetic_ThroughATransform_SaysWhatTheTransformDoes()
    {
        const int Length = 8;
        ArithmeticExpression[] inputs = [.. Enumerable.Range(0, 2 * Length).Select(index => new ArithmeticExpression.Variable(index))];
        var said = new ArithmeticExpression[Length];
        FourierByDefinition<FormulaArithmetic, ArithmeticExpression>.Transform(inputs.AsSpan(0, Length), 1, inputs.AsSpan(Length), 1, said);

        long[] numbers = [3, 1, 4, 1, 5, 9, 2, 6, 1, 2, 4, 8, 16, 32, 64, 128];
        var done = new long[Length];
        FourierByDefinition<IntegerArithmetic<CheckedInteger<long>, long>, long>.Transform(numbers.AsSpan(0, Length), 1, numbers.AsSpan(Length), 1, done);

        Assert.Equal(done, StraightLineProgram.Of(said).Read(new Evaluation<IntegerArithmetic<CheckedInteger<long>, long>, long>(numbers)).AsEnumerable());
    }

    [Fact]
    public void FormulaArithmetic_LeavesNeutralElementsOutAndNothingElse()
    {
        var (zero, one) = (FormulaArithmetic.Zero, FormulaArithmetic.One);
        var x = ArithmeticFormulas.X;

        Assert.All(
            [
                FormulaArithmetic.Add(x, zero), FormulaArithmetic.Add(zero, x), FormulaArithmetic.Subtract(x, zero),
                FormulaArithmetic.Multiply(x, one), FormulaArithmetic.Multiply(one, x), FormulaArithmetic.Divide(x, one),
            ],
            formula => Assert.Same(x, formula));
        Assert.Equal(x * zero, FormulaArithmetic.Multiply(x, zero));
        Assert.Equal(zero - x, FormulaArithmetic.Subtract(zero, x));
        Assert.Equal(one / x, FormulaArithmetic.Divide(one, x));
    }
}
