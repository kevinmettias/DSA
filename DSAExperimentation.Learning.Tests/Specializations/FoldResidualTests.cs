using System.Collections.Immutable;
using DSAExperimentation.Learning.Specializations;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Learning.Tests.Specializations;

public sealed class FoldResidualTests
{
    private static readonly int[] Numbers = [-3, -1, 0, 1, 2, 5];

    // Every question goes for a sum that may end anywhere. For one that must end at a leaf two of the three stay, whatever
    // is taken for an empty place: a missing child is not a child with nothing below it.
    [Fact]
    public void Of_ASum_KeepsTheQuestionsItNeeds()
    {
        Assert.All(ClosedFold.All, fold => Assert.Equal(fold.Name == "NearestLeaf" ? 3 : 1, fold.Residual.Program.Outcomes));
        Assert.All(ClosedFold.All, fold => Assert.Equal(4, fold.General.Outcomes));
    }

    // The law a step rests on is the weakest that will do. With less the questions stay.
    [Fact]
    public void Of_WithoutTheLawItNamed_KeepsMoreQuestions()
    {
        var path = ClosedFold.All.Single(fold => fold.Name == "LongestPath");
        ImmutableArray<SemiringRules> less = [SemiringRules.Neutral];

        Assert.Equal(1, path.Residual.Program.Outcomes);
        Assert.True(FoldResidual.Of(path.General, [less, less], isOneWelcome: false).Program.Outcomes > 1);
    }

    [Fact]
    public void Rules_HoldWhereTheirLawHolds()
    {
        AssertHold<PlusTimes<int>>(SemiringRules.Semiring, Numbers);
        AssertHold<MaxPlus<int>>(SemiringRules.Choosing, [.. Numbers, int.MinValue]);
        AssertHold<MinPlus<int>>(SemiringRules.Choosing, [.. Numbers, int.MaxValue]);
        AssertHold<MaxPlus<int>>(SemiringRules.NothingBelowOne, [0, 1, 2, 5]);
    }

    // The two laws that numbers do not have to keep: 2 + 2 is not 2, and a weight of -1 is worse than no step at all.
    [Fact]
    public void Rules_FailWhereTheirLawFails()
    {
        Assert.Throws<Xunit.Sdk.EqualException>(() => AssertHold<PlusTimes<int>>(SemiringRules.Choosing, Numbers));
        Assert.Throws<Xunit.Sdk.EqualException>(() => AssertHold<MaxPlus<int>>(SemiringRules.NothingBelowOne, Numbers));
    }

    private static void AssertHold<TSemiring>(SemiringRules rules, int[] values)
        where TSemiring : struct, ISemiringOperations<int>
    {
        foreach (var rule in rules.Rules)
        {
            foreach (var (first, second) in from first in values from second in values select (first, second))
            {
                var reading = new Reading<TSemiring>([first, second]);

                Assert.Equal(rule.Left.Fold(reading), rule.Right.Fold(reading));
            }
        }
    }

    private sealed class Reading<TSemiring>(int[] inputs) : ArithmeticExpression.IReading<int>
        where TSemiring : struct, ISemiringOperations<int>
    {
        public int Variable(int index) => inputs[index];

        public int Constant(long value) => value == 0 ? TSemiring.Zero : TSemiring.One;

        public int Sum(int left, int right) => TSemiring.Add(left, right);

        public int Difference(int left, int right) => throw new NotSupportedException();

        public int Product(int left, int right) => TSemiring.Multiply(left, right);

        public int Quotient(int left, int right) => throw new NotSupportedException();
    }
}
