using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class HaarWaveletTests
{
    [Fact]
    public void HaarWavelet_TransformsAConstantAndRoundTrips()
    {
        Assert.Equal([2, 0, 0, 0], HaarWavelet.Forward([1, 1, 1, 1]).Select(value => Math.Round(value)).ToArray());

        double[] signal = [1, 2, 3, 4];
        var transformed = HaarWavelet.Forward(signal);
        var reconstructed = HaarWavelet.Inverse(transformed);

        for (var index = 0; index < signal.Length; index++)
        {
            Assert.Equal(signal[index], reconstructed[index], 12);
        }

        Assert.Equal(signal.Sum(value => value * value), transformed.Sum(value => value * value), 12);
    }
}
