using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

// Statistical learning theory: VC dimension and Sauer-Shelah bound, PAC sample complexity,
// bias-variance decomposition and empirical Rademacher complexity.
public sealed class StatisticalLearningTests
{
    [Fact]
    public void VcDimension_ShattersTwoOfThreePoints() =>
        Assert.Equal(2, VcDimension.Of([0b000UL, 0b100UL, 0b010UL, 0b001UL, 0b111UL], 3));

    [Fact]
    public void SauerShelah_BoundsDistinctTraces()
    {
        Assert.Equal(1L + 7L + 21L + 35L, SauerShelah.Bound(7, 3));
        Assert.Equal(6L, SauerShelah.Bound(5, 1));
        Assert.Equal(1L, SauerShelah.Bound(5, 0));
    }

    [Fact]
    public void PacBound_IsPositiveAndGrowsWithConfidence()
    {
        var tight = PacLearning.SampleBound(0.1, 0.05, 10);
        var loose = PacLearning.SampleBound(0.1, 0.01, 10);

        Assert.True(tight > 0.0);
        Assert.True(loose > tight);
        Assert.Throws<ArgumentOutOfRangeException>(() => PacLearning.SampleBound(0.0, 0.05, 1));
    }

    [Fact]
    public void BiasVariance_SplitsTheSquaredError()
    {
        var (squaredBias, variance, total) = BiasVariance.Decompose([1.0, 3.0, 5.0], 2.0);

        Assert.Equal(1.0, squaredBias, 12);
        Assert.Equal(8.0 / 3.0, variance, 12);
        Assert.Equal(squaredBias + variance, total, 12);
    }

    [Fact]
    public void RademacherComplexity_MatchesKnownClasses()
    {
        Assert.Equal(0.0, RademacherComplexity.Empirical([[0.0, 0.0]]), 12);
        Assert.Equal(1.0, RademacherComplexity.Empirical([[1.0, 1.0], [1.0, -1.0], [-1.0, 1.0], [-1.0, -1.0]]), 12);
    }
}
