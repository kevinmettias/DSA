using DSAExperimentation.Domain.Mathematics.Constraints;

namespace DSAExperimentation.Tests.Domain.Mathematics.Constraints;

// The review's constraint capability: all-different stated once, checked by two strategies. The
// laws are the rule's, and the strategies are held to each other on every input shape.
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
    public void BothStrategies_AgreeOnRandomRuns()
    {
        var random = new Random(20261204);

        for (var sample = 0; sample < 200; sample++)
        {
            var values = new int[random.Next(0, 9)];

            for (var index = 0; index < values.Length; index++)
            {
                values[index] = random.Next(0, 5);
            }

            Assert.Equal(
                Holds<PairwiseAllDifferent<int>>(values),
                Holds<SortedAllDifferent<int>>(values));
        }
    }

    private static bool Holds<TStrategy>(int[] values)
        where TStrategy : struct, IAllDifferent<int>
        => TStrategy.Holds(values);
}
