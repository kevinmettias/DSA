using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class Daubechies4WaveletTests
{
    [Fact]
    public void Daubechies4Wavelet_RoundTripsAndPreservesEnergy()
    {
        double[] signal = [1, 2, 3, 4, 5, 6, 7, 8];
        var transformed = Daubechies4Wavelet.Forward(signal);
        var reconstructed = Daubechies4Wavelet.Inverse(transformed);

        for (var index = 0; index < signal.Length; index++)
        {
            Assert.Equal(signal[index], reconstructed[index], 9);
        }

        Assert.Equal(signal.Sum(value => value * value), transformed.Sum(value => value * value), 9);
    }
}
