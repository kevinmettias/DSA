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
}
