using DSAExperimentation.Domain.Mathematics.Relation.Constraint;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Constraint;

// The review's constraint capability: all-different stated once, checked by three strategies. The
// laws are the rule's, and the strategies are held to each other on every input shape. The rule needs
// only equality, so a value with no ordering is checked by the strategies that do not sort.
public sealed partial class AllDifferentTests
{
    [Fact]
    public void Holds_HandCases_AnswerTheConstraint()
    {
        Assert.True(Holds<PairwiseAllDifferent<int>>([]));
        Assert.True(Holds<PairwiseAllDifferent<int>>([7]));
        Assert.True(Holds<PairwiseAllDifferent<int>>([3, 1, 2]));
        Assert.False(Holds<PairwiseAllDifferent<int>>([3, 1, 3]));
        Assert.False(Holds<PairwiseAllDifferent<int>>([1, 2, 3, 1]));
    }

    [Fact]
    public void EveryStrategy_AgreesOnRandomRuns()
    {
        var random = new Random(20261204);

        for (var sample = 0; sample < 200; sample++)
        {
            var values = new int[random.Next(0, 9)];

            for (var index = 0; index < values.Length; index++)
            {
                values[index] = random.Next(0, 5);
            }

            var expected = Holds<PairwiseAllDifferent<int>>(values);
            Assert.Equal(expected, Holds<SortedAllDifferent<int>>(values));
            Assert.Equal(expected, Holds<HashedAllDifferent<int>>(values));
        }
    }

    [Fact]
    public void Holds_ValuesWithEqualityButNoOrder_AnswerTheConstraint()
    {
        Cell[] distinct = [new(0, 1), new(1, 0), new(1, 1)];
        Cell[] repeated = [new(0, 1), new(1, 0), new(0, 1)];

        Assert.True(PairwiseAllDifferent<Cell>.Holds(distinct));
        Assert.True(HashedAllDifferent<Cell>.Holds(distinct));
        Assert.False(PairwiseAllDifferent<Cell>.Holds(repeated));
        Assert.False(HashedAllDifferent<Cell>.Holds(repeated));
    }

    private static bool Holds<TStrategy>(int[] values)
        where TStrategy : struct, IAllDifferent<int>
        => TStrategy.Holds(values);

    // A coordinate: equal when both components are, with no meaningful order - the case the
    // equality-only contract exists for.
    private readonly record struct Cell(int Row, int Column);
}
