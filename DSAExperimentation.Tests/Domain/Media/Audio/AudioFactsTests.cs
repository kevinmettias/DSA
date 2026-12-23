using DSAExperimentation.Domain.Media.Audio;

namespace DSAExperimentation.Tests.Domain.Media.Audio;

// The equal-tempered scale and the linear, mu-law and A-law amplitude encodings.
public sealed class AudioFactsTests
{
    [Fact]
    public void EqualTemperament_DoublesEachOctaveAroundA4()
    {
        Assert.Equal(440.0, EqualTemperament.Frequency(0), 12);
        Assert.Equal(880.0, EqualTemperament.Frequency(12), 12);
        Assert.Equal(220.0, EqualTemperament.Frequency(-12), 12);
        Assert.Equal(12.0, EqualTemperament.SemitonesFromReference(880.0), 12);
        Assert.Equal(7.0, EqualTemperament.SemitonesFromReference(EqualTemperament.Frequency(7)), 12);
    }

    [Fact]
    public void LinearPcm_ClipsAndRoundTrips()
    {
        Assert.Equal(short.MaxValue, LinearPcm.FromNormalized(2.0));
        Assert.Equal(short.MinValue + 1, LinearPcm.FromNormalized(-2.0));
        Assert.Equal(0, LinearPcm.FromNormalized(0.0));
        Assert.Equal(0.5, LinearPcm.ToNormalized(LinearPcm.FromNormalized(0.5)), 4);
    }

    [Fact]
    public void CompandingEncodings_RoundTripWithinTheirQuantization()
    {
        short[] samples = [-30000, -1000, -100, 0, 100, 1000, 30000];

        foreach (var sample in samples)
        {
            var mu = MuLaw.Decode(MuLaw.Encode(sample));
            var a = ALaw.Decode(ALaw.Encode(sample));
            var tolerance = 0.05 * Math.Abs(sample) + 256;

            Assert.InRange(mu, sample - tolerance, sample + tolerance);
            Assert.InRange(a, sample - tolerance, sample + tolerance);
        }

        Assert.Equal(0, MuLaw.Decode(MuLaw.Encode(0)));
        Assert.Equal(8, ALaw.Decode(ALaw.Encode(0)));
    }
}
