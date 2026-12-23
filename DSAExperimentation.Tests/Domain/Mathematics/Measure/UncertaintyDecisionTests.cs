using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class UncertaintyDecisionTests
{
    [Fact]
    public void UncertaintyDecision_ComputesMaximinAndRegret()
    {
        double[][] payoffs = [[1.0, 4.0], [3.0, 2.0]];
        Assert.Equal(2.0, UncertaintyDecision.Maximin(payoffs), 12);
        Assert.Equal(2.0, UncertaintyDecision.MinimaxRegret(payoffs), 12);
    }
}
