using DSAExperimentation.Transformations.LinearMaps.Unitary;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Unitary;

public sealed class FaultToleranceModelsTests
{
    [Fact]
    public void RepetitionCode_ErrorRateImprovesBelowThresholdAndWorsensAbove()
    {
        Assert.Equal(0.028, FaultToleranceModels.RepetitionLogicalErrorRate(new(0.1), 3), 9);
        Assert.True(FaultToleranceModels.RepetitionLogicalErrorRate(new(0.1), 5)
            < FaultToleranceModels.RepetitionLogicalErrorRate(new(0.1), 3));
        Assert.True(FaultToleranceModels.RepetitionLogicalErrorRate(new(0.6), 5)
            > FaultToleranceModels.RepetitionLogicalErrorRate(new(0.6), 3));
        Assert.Equal(0.5, FaultToleranceModels.RepetitionThreshold, 12);
    }

    // The binomial coefficients of a distance over a thousand exceed the largest double.
    [Fact]
    public void RepetitionCode_OfALargeDistance_HasATinyErrorRate()
    {
        Assert.InRange(FaultToleranceModels.RepetitionLogicalErrorRate(new(0.4), 1021), 5.31e-11, 5.33e-11);
        Assert.Equal(0.5, FaultToleranceModels.RepetitionLogicalErrorRate(new(0.5), 2001), 9);
        Assert.Equal(0.0, FaultToleranceModels.RepetitionLogicalErrorRate(new(0.0), 1021));
        Assert.Equal(1.0, FaultToleranceModels.RepetitionLogicalErrorRate(new(1.0), 1021), 12);
    }
}
