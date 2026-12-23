using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class NyquistSamplingTests
{
    [Fact]
    public void NyquistSampling_RequiresTwiceBandwidthAndFoldsAliases()
    {
        Assert.Equal(6, NyquistSampling.NyquistRate(3), 12);
        Assert.True(NyquistSampling.IsDeterminedBySamples(3, 6));
        Assert.False(NyquistSampling.IsDeterminedBySamples(3, 5));
        Assert.Equal(1, NyquistSampling.AliasedFrequency(9, 10), 12);
        Assert.Equal(4, NyquistSampling.AliasedFrequency(6, 10), 12);
        Assert.Equal(0.5, NyquistSampling.BinSpacing(4, 8), 12);
    }
}
