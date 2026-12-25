using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class PacLearningTests
{
    // The least m with 4 g(2m) exp(-ε²m/8) ≤ δ, worked out with exact binomial sums outside this
    // library. A class of dimension 0 has growth 1, so there m is (8/ε²) ln(4/δ) rounded up.
    [Theory]
    [InlineData(0.1, 0.05, 0, 3506)]
    [InlineData(0.1, 0.05, 1, 11544)]
    [InlineData(0.1, 0.05, 10, 88053)]
    [InlineData(0.1, 0.01, 10, 89468)]
    [InlineData(0.5, 0.05, 3, 790)]
    [InlineData(0.05, 0.1, 2, 86800)]
    [InlineData(0.9, 0.9, 40, 2247)]
    public void SampleBound_IsTheLeastSizeTheInequalityAllows(double epsilon, double delta, int vcDimension, long expected)
    {
        Assert.Equal(expected, PacLearning.SampleBound(epsilon, delta, vcDimension));
        Assert.True(PacLearning.FailureBound(expected, epsilon, vcDimension) <= delta);
        Assert.True(PacLearning.FailureBound(expected - 1, epsilon, vcDimension) > delta);
    }

    // 4 · 3 · e^(-1/8) for one sample and a class that splits two points in three ways, capped at 1.
    [Fact]
    public void FailureBound_IsAProbability()
    {
        Assert.Equal(1.0, PacLearning.FailureBound(1, 1.0, 1));
        Assert.Equal(4.0 * Math.Exp(-12.5), PacLearning.FailureBound(100, 1.0, 0), 15);
        Assert.Equal(4.0 * 201.0 * Math.Exp(-12.5), PacLearning.FailureBound(100, 1.0, 1), 12);
    }

    [Theory]
    [InlineData(0.0, 0.05, 1)]
    [InlineData(1.0, 0.05, 1)]
    [InlineData(0.1, 0.0, 1)]
    [InlineData(0.1, 1.0, 1)]
    [InlineData(0.1, 0.05, -1)]
    public void SampleBound_RefusesParametersOutsideTheirRange(double epsilon, double delta, int vcDimension) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PacLearning.SampleBound(epsilon, delta, vcDimension));
}
