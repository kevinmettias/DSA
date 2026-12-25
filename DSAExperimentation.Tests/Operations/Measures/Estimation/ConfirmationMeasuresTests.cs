using DSAExperimentation.Operations.Measures.Estimation;

namespace DSAExperimentation.Tests.Operations.Measures.Estimation;

public sealed class ConfirmationMeasuresTests
{
    [Fact]
    public void ConfirmationMeasures_ComputePosteriorDifferenceAndLikelihoodRatio()
    {
        Assert.Equal(0.8, ConfirmationMeasures.Posterior(new(0.5), new(0.8), new(0.2)), 12);
        Assert.Equal(0.3, ConfirmationMeasures.Difference(new(0.5), new(0.8), new(0.2)), 12);
        Assert.Equal(Math.Log(4), ConfirmationMeasures.LogLikelihoodRatio(new(0.8), new(0.2)), 12);
    }
}
