using System.Numerics;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs.Acyclic.Circuits;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

using BigFraction = Fraction<CheckedInteger<BigInteger>, BigInteger>;
using Doubles = FloatingPlusTimes<double>;
using Fractions = FieldArithmetic<Fraction<CheckedInteger<BigInteger>, BigInteger>, Fraction<CheckedInteger<BigInteger>, BigInteger>>;
using Integers = IntegerArithmetic<CheckedInteger<BigInteger>, BigInteger>;
using Words = WrappedInteger<ArithmeticRewriterTests.SixBits>;

public sealed class ArithmeticRewriterTests
{
    private static readonly ArithmeticExpression X = ArithmeticFormulas.X;
    private static readonly ArithmeticExpression Y = ArithmeticFormulas.Y;
    private static readonly PricedOperations Operations = new(OperationPrices.Each, "operations counted in the formula");

    [Fact]
    public void Constructor_RegroupingASumOfDoubles_NeedsTheCallerToAcceptTheError()
    {
        var regroup = ArithmeticRules.All.Where(rule => rule.Law == ArithmeticLaw.SumsRegroup).ToArray();
        var error = Doubles.ErrorOf(ArithmeticLaw.SumsRegroup)!.Value;

        Assert.Throws<ArgumentException>(() => new ArithmeticRewriter<Doubles, double>(regroup));
        Assert.Throws<ArgumentException>(() => new ArithmeticRewriter<Doubles, double>(regroup, error * 0.99));
        Assert.NotNull(new ArithmeticRewriter<Doubles, double>(regroup, error));
        Assert.NotNull(new ArithmeticRewriter<Integers, BigInteger>(regroup));
    }

    // (a / b) · b is not a over integers, by any margin.
    [Fact]
    public void Constructor_ALawThatDoesNotHold_IsRefusedWhateverIsAccepted() => Assert.Throws<ArgumentException>(() =>
        new ArithmeticRewriter<Integers, BigInteger>(ArithmeticRules.All, double.PositiveInfinity));

    // x·3 + x·5 takes three adders. x·(3 + 5) only moves the wires, and its one gate makes the 0 that comes in behind them.
    [Fact]
    public void Cheapest_ByGates_FindsTheFormulaThatOnlyMovesTheWires()
    {
        var formula = (X * Number(3)) + (X * Number(5));
        var chosen = new ArithmeticRewriter<Words, long>(ArithmeticRules.KeptBy<Words, long>()).Cheapest(formula, new GateCost(6));

        Assert.True(new GateCost(6).Of(formula) > 30);
        Assert.Equal(1, chosen.Cost);
        Assert.Equal("gates counted in the circuit for words of 6 bits", chosen.Measurement);
        Assert.Equal([ArithmeticLaw.ProductsDistribute], chosen.Steps.Select(step => step.Law));
        for (var word = -32; word < 32; word++)
        {
            var reading = new Evaluation<Words, long>([word]);
            Assert.Equal(formula.Fold(reading), chosen.Formula.Fold(reading));
        }
    }

    // x + x and x·2 are one operation each, and in gates the second is an adder less. So the two costs choose differently.
    [Fact]
    public void Cheapest_ByAnotherCost_CanChooseAnotherFormula()
    {
        var rewriter = new ArithmeticRewriter<Words, long>(ArithmeticRules.KeptBy<Words, long>());

        var byOperations = rewriter.Cheapest(X + X, Operations);
        var byGates = rewriter.Cheapest(X + X, new GateCost(6));

        Assert.Equal(X + X, byOperations.Formula);
        Assert.Empty(byOperations.Steps);
        Assert.Equal(Operations.Measurement, byOperations.Measurement);
        Assert.Equal(1, byGates.Cost);
        Assert.Equal(X * Number(2), byGates.Formula);
    }

    // Over doubles the same search keeps the formula as it is, until the caller accepts the error of distributing.
    [Fact]
    public void Cheapest_OverDoubles_SavesAProductOnlyWhenTheErrorIsAccepted()
    {
        var formula = (X * Y) + (X * Number(7));
        var exact = new ArithmeticRewriter<Doubles, double>(ArithmeticRules.KeptBy<Doubles, double>()).Cheapest(formula, Operations);
        var rounded = new ArithmeticRewriter<Doubles, double>(ArithmeticRules.KeptBy<Doubles, double>(1e-15), 1e-15)
            .Cheapest(formula, Operations, 500);

        Assert.True(exact.IsComplete);
        Assert.Equal(3, exact.Cost);
        Assert.Equal(2, rounded.Cost);
    }

    // The number of ways to write a sum of n different terms: n! orders for each of the ways to put in the parentheses.
    [Theory]
    [InlineData(2, 2)]
    [InlineData(3, 12)]
    [InlineData(4, 120)]
    [InlineData(5, 1680)]
    public void Cheapest_ComparesEveryWayToWriteASum(int terms, int expected)
    {
        var rules = ArithmeticRules.All.Where(rule => rule.Law is ArithmeticLaw.SumsCommute or ArithmeticLaw.SumsRegroup).ToArray();
        var sum = Enumerable.Range(1, terms - 1).Aggregate(X, (total, input) => total + new ArithmeticExpression.Variable(input));
        var cost = new CountingCost();
        var rewriter = new ArithmeticRewriter<Integers, BigInteger>(rules);

        Assert.True(rewriter.Cheapest(sum, cost, expected).IsComplete);
        Assert.Equal(expected, cost.Asked.Count);
        Assert.False(rewriter.Cheapest(sum, cost, expected - 1).IsComplete);
    }

    // Formulas drawn at random, with a hundred that the rules reach from each, over fractions. Each of the hundred must have
    // the value of the first one wherever the first one has a value.
    [Fact]
    public void Cheapest_EveryFormulaItCompares_HasTheValueOfTheFirst()
    {
        var random = new Random(20261225);
        var rewriter = new ArithmeticRewriter<Fractions, BigFraction>(ArithmeticRules.All);
        BigFraction[][] points = [[new(1, 2), new(-3, 1), new(5, 7)], [new(2, 1), new(2, 1), new(-1, 3)], [new(0, 1), new(4, 1), new(4, 1)]];
        var compared = 0;

        for (var draw = 0; draw < 100; draw++)
        {
            var formula = ArithmeticFormulas.Draw(random, 5, withQuotients: true);
            var cost = new CountingCost();
            var chosen = rewriter.Cheapest(formula, cost, 100);

            Assert.Equal(cost.Asked.Min(NodesOf), chosen.Cost);
            Assert.Equal(chosen.Cost, NodesOf(chosen.Formula));
            foreach (var point in points)
            {
                if (ValueOf(formula, point) is { } value)
                {
                    Assert.All(cost.Asked, other => Assert.Equal(value, ValueOf(other, point)));
                    compared += cost.Asked.Count;
                }
            }
        }

        Assert.True(compared > 5_000);
    }

    private static BigFraction? ValueOf(ArithmeticExpression formula, BigFraction[] point)
    {
        try
        {
            return formula.Fold(new Evaluation<Fractions, BigFraction>(point));
        }
        catch (DivideByZeroException)
        {
            return null;
        }
    }

    private static double NodesOf(ArithmeticExpression formula) => TermPosition<ArithmeticExpression>.In(formula).Count();

    private static ArithmeticExpression Number(long value) => ArithmeticFormulas.Number(value);

    internal readonly struct SixBits : IWordWidth
    {
        public static int Bits => 6;
    }

    // The number of nodes as the cost, with a list of what was asked about.
    private sealed class CountingCost : IFormulaCost
    {
        public List<ArithmeticExpression> Asked { get; } = [];

        public string Measurement => "nodes counted in the formula";

        public double Of(ArithmeticExpression expression)
        {
            Asked.Add(expression);
            return NodesOf(expression);
        }
    }
}
