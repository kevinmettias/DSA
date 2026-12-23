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
}
