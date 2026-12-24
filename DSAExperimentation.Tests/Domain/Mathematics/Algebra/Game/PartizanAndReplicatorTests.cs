using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Game;

// Partizan outcome classes and replicator dynamics.
public sealed class PartizanAndReplicatorTests
{
    [Fact]
    public void PartizanGames_HaveTheirOutcomeClasses()
    {
        Assert.Equal(PartizanOutcome.PreviousPlayerWins, PartizanGame.Zero.Outcome());
        Assert.Equal(PartizanOutcome.NextPlayerWins, PartizanGame.Star.Outcome());
        Assert.Equal(PartizanOutcome.LeftWins, PartizanGame.One.Outcome());
        var negativeOne = new PartizanGame([], [PartizanGame.Zero]);
        Assert.Equal(PartizanOutcome.RightWins, negativeOne.Outcome());
    }

    [Fact]
    public void SurrealNumbers_DoDyadicArithmeticAndOrdering()
    {
        var half = SurrealNumber.Create(1, 1);
        var one = SurrealNumber.One;

        Assert.Equal(one, half + half);
        Assert.True(half.CompareTo(one) < 0);
        Assert.Equal(SurrealNumber.Create(3, 0), half * SurrealNumber.Create(6, 0));
        Assert.Equal(SurrealNumber.Create(-1, 1), -half);
    }

    [Fact]
    public void RepeatedGame_DiscountsPeriodPayoffs() =>
        Assert.Equal(1.0 + 0.5 + 0.25, RepeatedGame.DiscountedPayoff([1.0, 1.0, 1.0], 0.5), 12);

    [Fact]
    public void CooperativeCore_AdmitsOnlyCoalitionProofAllocations()
    {
        double[] value = [0.0, 1.0, 1.0, 2.0];

        Assert.True(CooperativeGame.IsInCore([1.0, 1.0], value));
        Assert.False(CooperativeGame.IsInCore([0.5, 1.5], value));
    }

    [Fact]
    public void ReplicatorDynamics_FavoursTheDominantStrategy()
    {
        double[][] payoffs = [[1.0, 1.0], [0.0, 0.0]];
        var next = ReplicatorDynamics.Step([0.5, 0.5], payoffs, 0.5);

        Assert.True(next[0] > 0.5);
        Assert.True(next[1] < 0.5);
        Assert.Equal(1.0, next[0] + next[1], 12);
    }

    // 2^40 + 2^-32 needs a 73-bit numerator and 1 + 2^-64 a 65-bit one; 2^62 - 1/2 is (2^63 - 1)/2,
    // which fits although 2^62 scaled to halves does not.
    [Fact]
    public void SurrealAddition_ThrowsExactlyWhenTheSumHasNoLongNumerator()
    {
        Assert.Throws<OverflowException>(() => SurrealNumber.Create(1L << 40, 0) + SurrealNumber.Create(1, 32));
        Assert.Throws<OverflowException>(() => SurrealNumber.One + SurrealNumber.Create(1, 64));
        Assert.Throws<OverflowException>(() => -SurrealNumber.Create(long.MinValue, 0));
        Assert.Equal(
            SurrealNumber.Create(long.MaxValue, 1),
            SurrealNumber.Create(1L << 62, 0) + SurrealNumber.Create(-1, 1));
    }

    [Fact]
    public void SurrealOrdering_HoldsForDenominatorsBeyondOneHundredTwentyEightBits()
    {
        var tiny = SurrealNumber.Create(1, 128);

        Assert.True(SurrealNumber.One.CompareTo(tiny) > 0);
        Assert.True(tiny.CompareTo(SurrealNumber.One) < 0);
        Assert.True(tiny.CompareTo(SurrealNumber.Zero) > 0);
        Assert.True((-tiny).CompareTo(SurrealNumber.Zero) < 0);
        Assert.True(SurrealNumber.Create(1, 300).CompareTo(tiny) < 0);
    }
}
