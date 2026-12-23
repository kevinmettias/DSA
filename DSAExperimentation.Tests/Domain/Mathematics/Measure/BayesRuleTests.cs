using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class BayesRuleTests
{
    [Fact]
    public void BayesRule_ComputesThePosterior()
    {
        Assert.Equal(0.01 / 0.109, BayesRule.Posterior(0.01, 1.0, 0.1), 12);
    }
}
