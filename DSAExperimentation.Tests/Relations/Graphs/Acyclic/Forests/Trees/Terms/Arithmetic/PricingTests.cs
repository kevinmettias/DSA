using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

public sealed class PricingTests
{
    // (x + 1) · (x + 1) / y − x
    private static readonly ArithmeticExpression Formula =
        ((ArithmeticFormulas.X + ArithmeticFormulas.Number(1)) * (ArithmeticFormulas.X + ArithmeticFormulas.Number(1)) / ArithmeticFormulas.Y)
        - ArithmeticFormulas.X;

    [Fact]
    public void Fold_WithOneForEachOperation_CountsTheOperations() => Assert.Equal(5, Formula.Fold(new Pricing(OperationPrices.Each)));

    // Four inputs, two constants, two sums, a difference, a product and a quotient: each has a digit of its own.
    [Fact]
    public void Fold_WithAPriceForEachKind_PaysForEveryNode() =>
        Assert.Equal(111_224, Formula.Fold(new Pricing(new(1, 10, 100, 1000, 10_000, 100_000))));

    [Fact]
    public void Each_AndTheStackProgram_CountTheSameOperations()
    {
        var program = StackProgram.Of(Formula);

        Assert.Equal(
            program.Instructions.Count(one => one.Operation is not (ArithmeticOperation.Input or ArithmeticOperation.Constant)),
            Formula.Fold(new Pricing(OperationPrices.Each)));
    }
}
