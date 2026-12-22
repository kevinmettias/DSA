using DSAExperimentation.Domain.Mathematics.Relation.Constraint;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Constraint;

// The review's constraint capability: no value more often than a limit, with all-different as its
// limit-one base case. The two strategies must agree on every run and limit.
public sealed partial class MaximumMultiplicityTests
{
    [Fact]
    public void Holds_HandCases_AnswerTheConstraint()
    {
        Assert.True(Holds<PairwiseMaximumMultiplicity<int>>([], 0));
        Assert.True(Holds<PairwiseMaximumMultiplicity<int>>([1, 2, 3], 1));
        Assert.False(Holds<PairwiseMaximumMultiplicity<int>>([1, 2, 1], 1));
        Assert.True(Holds<PairwiseMaximumMultiplicity<int>>([1, 2, 1], 2));
        Assert.False(Holds<PairwiseMaximumMultiplicity<int>>([3, 3, 3], 2));
        Assert.False(Holds<PairwiseMaximumMultiplicity<int>>([1, 2, 3], 0));
    }

    [Fact]
    public void LimitOne_AgreesWithAllDifferent()
    {
        var random = new Random(20261205);

        for (var sample = 0; sample < 100; sample++)
        {
            var values = new int[random.Next(0, 8)];

            for (var index = 0; index < values.Length; index++)
            {
                values[index] = random.Next(0, 4);
            }

            Assert.Equal(
                Holds<PairwiseAllDifferent<int>>(values),
                Holds<PairwiseMaximumMultiplicity<int>>(values, 1));
        }
    }

    [Fact]
    public void EveryStrategy_AgreesOnRandomRuns()
    {
        var random = new Random(11);

        for (var sample = 0; sample < 200; sample++)
        {
            var values = new int[random.Next(0, 9)];

            for (var index = 0; index < values.Length; index++)
            {
                values[index] = random.Next(0, 4);
            }

            var limit = random.Next(0, 4);

            var expected = Holds<PairwiseMaximumMultiplicity<int>>(values, limit);
            Assert.Equal(expected, Holds<SortedMaximumMultiplicity<int>>(values, limit));
            Assert.Equal(expected, Holds<HashedMaximumMultiplicity<int>>(values, limit));
        }
    }

    [Fact]
    public void NegativeLimit_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Holds<PairwiseMaximumMultiplicity<int>>([1], -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Holds<SortedMaximumMultiplicity<int>>([1], -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Holds<HashedMaximumMultiplicity<int>>([1], -1));
    }

    private static bool Holds<TStrategy>(int[] values, int limit)
        where TStrategy : struct, IMaximumMultiplicity<int>
        => TStrategy.Holds(values, limit);

    private static bool Holds<TStrategy>(int[] values)
        where TStrategy : struct, IAllDifferent<int>
        => TStrategy.Holds(values);
}
