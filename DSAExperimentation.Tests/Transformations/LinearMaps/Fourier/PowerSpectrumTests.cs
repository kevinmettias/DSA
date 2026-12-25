using DSAExperimentation.Transformations.LinearMaps.Fourier;
using DSAExperimentation.Transformations.LinearMaps.Fourier.Windows;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Fourier;

public sealed class PowerSpectrumTests
{
    // Parseval's equation: over all frequencies the density adds up to the mean square, for an even and an odd piece.
    [Theory]
    [InlineData(64)]
    [InlineData(45)]
    public void Of_AddsUpToTheMeanSquare(int length)
    {
        var random = new Random(4);
        double[] samples = [.. Enumerable.Range(0, length).Select(_ => random.NextDouble() - 0.3)];
        var spectrum = PowerSpectrum.Of(samples, sampleRate: 1000, length, default(RectangularWindow));

        Assert.Equal(samples.Average(sample => sample * sample), spectrum.Densities.Sum() * 1000 / length, 12);
        Assert.Equal((length / 2) + 1, spectrum.Frequencies.Count);
        Assert.Equal((length / 2) * 1000.0 / length, spectrum.Frequencies[^1], 9);
    }

    // A wave of height 3 has the power 9/2, all of it near its frequency, also where that lies between two of the spectrum's.
    [Fact]
    public void Of_FindsAWaveAndItsPower()
    {
        const double Rate = 8000;
        const double Frequency = 441.7;
        double[] samples = [.. Enumerable.Range(0, 20_000).Select(index => 3 * Math.Sin(2 * Math.PI * Frequency * index / Rate))];
        var spectrum = PowerSpectrum.Of(samples, Rate, 1000, default(HannWindow));
        var loudest = Enumerable.Range(0, spectrum.Densities.Count).MaxBy(index => spectrum.Densities[index]);
        var near = Enumerable.Range(0, spectrum.Densities.Count).Where(index => Math.Abs(spectrum.Frequencies[index] - Frequency) < 40).Sum(index => spectrum.Densities[index]);

        Assert.InRange(spectrum.Frequencies[loudest], Frequency - 8, Frequency + 8);
        Assert.Equal(4.5, near * 8, 0.01);
    }

    // Even noise of variance 1/12 has the same density everywhere, twice its variance over the rate, and more pieces show
    // it more evenly.
    [Fact]
    public void Of_ShowsNoiseMoreEvenlyWithMorePieces()
    {
        var random = new Random(9);
        double[] samples = [.. Enumerable.Range(0, 1 << 15).Select(_ => random.NextDouble() - 0.5)];
        double SpreadOf(int pieceLength)
        {
            double[] inner = [.. PowerSpectrum.Of(samples, 1, pieceLength, default(HannWindow)).Densities.Skip(2).SkipLast(2)];
            Assert.Equal(1.0 / 6, inner.Average(), 0.01);
            return Math.Sqrt(inner.Average(density => Math.Pow(density - (1.0 / 6), 2))) * 6;
        }

        Assert.Equal(1, SpreadOf(1 << 15), 0.1);
        Assert.InRange(SpreadOf(256), 0.03, 0.15);
    }

    [Fact]
    public void Of_RefusesAPieceLongerThanTheSignal() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => PowerSpectrum.Of(new double[10], 1, 11, default(HannWindow)));
}
