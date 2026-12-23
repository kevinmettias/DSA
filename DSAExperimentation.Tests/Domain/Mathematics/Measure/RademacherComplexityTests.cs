using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class RademacherComplexityTests
{
    [Fact]
    public void RademacherComplexity_MatchesKnownClasses()
    {
        Assert.Equal(0.0, RademacherComplexity.Empirical([[0.0, 0.0]]), 12);
        Assert.Equal(1.0, RademacherComplexity.Empirical([[1.0, 1.0], [1.0, -1.0], [-1.0, 1.0], [-1.0, -1.0]]), 12);
    }
}
