using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ContractionIterationTests
{
    [Fact]
    public void ContractionIteration_ApproachesItsFixedPoint()
    {
        var iterates = ContractionIteration.Iterate(value => (value + 2) / 2, 0, 10);
        Assert.InRange(iterates[^1], 1.99, 2.0);
        Assert.True(iterates[5] > iterates[1]);
    }
}
