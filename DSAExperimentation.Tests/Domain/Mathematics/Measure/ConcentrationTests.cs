using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class ConcentrationTests
{
    [Fact]
    public void Concentration_BoundsShrinkWithSamples()
    {
        Assert.Equal(0.25, Concentration.Markov(1.0, 4.0), 12);
        Assert.Equal(0.25, Concentration.Chebyshev(1.0, 2.0), 12);
        Assert.True(Concentration.ChernoffBernoulli(100, 0.5, 0.1) < Concentration.ChernoffBernoulli(10, 0.5, 0.1));
        Assert.True(Concentration.ChernoffBernoulli(100, 0.5, 0.1) > 0.0);
        Assert.True(Concentration.Hoeffding(100, 1.0, 0.1) < Concentration.Hoeffding(10, 1.0, 0.1));
        Assert.True(Concentration.Hoeffding(100, 1.0, 0.1) > 0.0);
    }
}
