using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class PacLearningTests
{
    [Fact]
    public void PacBound_IsPositiveAndGrowsWithConfidence()
    {
        var tight = PacLearning.SampleBound(0.1, 0.05, 10);
        var loose = PacLearning.SampleBound(0.1, 0.01, 10);

        Assert.True(tight > 0.0);
        Assert.True(loose > tight);
        Assert.Throws<ArgumentOutOfRangeException>(() => PacLearning.SampleBound(0.0, 0.05, 1));
    }
}
