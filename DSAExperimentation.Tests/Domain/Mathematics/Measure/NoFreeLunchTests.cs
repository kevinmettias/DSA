using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class NoFreeLunchTests
{
    [Fact]
    public void NoFreeLunch_EveryDeterministicLearnerAveragesHalfAccuracy()
    {
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(_ => true, 3), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(labels => labels[0], 3), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(labels => labels.Count > 1 && labels[1], 4), 12);
    }
}
