using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class BayesianConditioningTests
{
    [Fact]
    public void BayesianConditioning_NormalizesLikelihoodWeightedPrior()
    {
        var posterior = BayesianConditioning.Condition([0.4, 0.6], [0.5, 1.0]);

        Assert.Equal(0.2 / 0.8, posterior[0], 12);
        Assert.Equal(0.6 / 0.8, posterior[1], 12);
        Assert.Equal(1, posterior.Sum(), 12);
    }
}
