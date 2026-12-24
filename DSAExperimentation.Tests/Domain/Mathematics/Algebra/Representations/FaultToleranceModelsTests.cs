using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class FaultToleranceModelsTests
{
    [Fact]
    public void RepetitionCode_ErrorRateImprovesBelowThresholdAndWorsensAbove()
    {
        Assert.Equal(0.028, FaultToleranceModels.RepetitionLogicalErrorRate(0.1, 3), 9);
        Assert.True(FaultToleranceModels.RepetitionLogicalErrorRate(0.1, 5)
            < FaultToleranceModels.RepetitionLogicalErrorRate(0.1, 3));
        Assert.True(FaultToleranceModels.RepetitionLogicalErrorRate(0.6, 5)
            > FaultToleranceModels.RepetitionLogicalErrorRate(0.6, 3));
        Assert.Equal(0.5, FaultToleranceModels.RepetitionThreshold, 12);
    }

    // The binomial coefficients of a distance over a thousand exceed the largest double.
    [Fact]
    public void RepetitionCode_OfALargeDistance_HasATinyErrorRate()
    {
        Assert.InRange(FaultToleranceModels.RepetitionLogicalErrorRate(0.4, 1021), 5.31e-11, 5.33e-11);
        Assert.Equal(0.5, FaultToleranceModels.RepetitionLogicalErrorRate(0.5, 2001), 9);
        Assert.Equal(0.0, FaultToleranceModels.RepetitionLogicalErrorRate(0.0, 1021));
        Assert.Equal(1.0, FaultToleranceModels.RepetitionLogicalErrorRate(1.0, 1021), 12);
    }
}
