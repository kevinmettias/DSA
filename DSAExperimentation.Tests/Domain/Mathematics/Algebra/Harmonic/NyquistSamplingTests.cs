using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class NyquistSamplingTests
{
    [Fact]
    public void NyquistSampling_RequiresTwiceBandwidthAndFoldsAliases()
    {
        Assert.Equal(6, NyquistSampling.NyquistRate(3), 12);
        Assert.True(NyquistSampling.IsDeterminedBySamples(3, 6.01));

        // A sine at 3 Hz is in the band, and 6 samples a second catch it at its zeros only, as they do the zero signal.
        Assert.All(Enumerable.Range(0, 12), sample => Assert.Equal(0, Math.Sin(2 * Math.PI * 3 * sample / 6), 12));
        Assert.False(NyquistSampling.IsDeterminedBySamples(3, 6));
        Assert.False(NyquistSampling.IsDeterminedBySamples(3, 5));
        Assert.Equal(1, NyquistSampling.AliasedFrequency(9, 10), 12);
        Assert.Equal(4, NyquistSampling.AliasedFrequency(6, 10), 12);
        Assert.Equal(0.5, NyquistSampling.BinSpacing(4, 8), 12);
    }
}
