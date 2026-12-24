using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class RaoBlackwellTests
{
    [Fact]
    public void RaoBlackwell_ConditioningDoesNotIncreaseVariance()
    {
        var (original, conditioned) = RaoBlackwell.Variances(
            2, 0.5, sample => sample[0]);
        Assert.True(conditioned < original);
        Assert.Equal(0.125, conditioned, 12);

        var conditional = RaoBlackwell.ConditionalExpectations(2, 0.5, sample => sample[0]);
        Assert.Equal([0.0, 0.5, 1.0], conditional);
    }

    // The number of successes is sufficient: given it, every arrangement is equally likely, whatever the probability.
    [Theory]
    [InlineData(0.0)]
    [InlineData(1e-200)]
    [InlineData(0.3)]
    [InlineData(1.0)]
    public void ConditionalExpectations_DoNotDependOnTheProbability(double probability) =>
        Assert.Equal([0.0, 0.5, 1.0], RaoBlackwell.ConditionalExpectations(2, probability, sample => sample[0]));

    // One observation has variance p(1-p), and the mean of n of them p(1-p)/n.
    [Fact]
    public void Variances_OfTheFirstObservation_AreThoseOfOneAndOfTheMean()
    {
        var (original, conditioned) = RaoBlackwell.Variances(6, 0.3, sample => sample[0]);

        Assert.Equal(0.21, original, 12);
        Assert.Equal(0.035, conditioned, 12);
    }

    [Fact]
    public void TooManyObservations_AreRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => RaoBlackwell.Variances(32, 0.5, _ => 1.0));
        Assert.Throws<ArgumentOutOfRangeException>(() => RaoBlackwell.ConditionalExpectations(32, 0.5, _ => 1.0));
    }
}
