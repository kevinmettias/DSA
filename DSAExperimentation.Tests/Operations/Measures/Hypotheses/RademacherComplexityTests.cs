using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class RademacherComplexityTests
{
    [Fact]
    public void RademacherComplexity_MatchesKnownClasses()
    {
        Assert.Equal(0.0, RademacherComplexity.Empirical([[0.0, 0.0]]), 12);
        Assert.Equal(1.0, RademacherComplexity.Empirical([[1.0, 1.0], [1.0, -1.0], [-1.0, 1.0], [-1.0, -1.0]]), 12);
    }

    // 2^31 sign patterns no longer fit the counter, and trying them all would take hours.
    [Theory]
    [InlineData(31)]
    [InlineData(32)]
    [InlineData(40)]
    public void Empirical_RefusesASampleWithTooManySignPatterns(int samples) =>
        Assert.Throws<ArgumentException>(() => RademacherComplexity.Empirical([[.. Enumerable.Repeat(1.0, samples)]]));
}
