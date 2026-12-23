using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class SignalAnalysisTests
{
    [Fact]
    public void FastFourierTransform_MatchesNaiveDftAndRoundTrips()
    {
        Complex[] input = [1, 2, 0, -1, 3, 0, 2, 1];
        var transformed = FastFourierTransform.Forward(input);
        var inverse = FastFourierTransform.Inverse(transformed);

        for (var frequency = 0; frequency < input.Length; frequency++)
        {
            var naive = Complex.Zero;
            for (var position = 0; position < input.Length; position++)
            {
                var angle = -2 * Math.PI * frequency * position / input.Length;
                naive += input[position] * Complex.FromPolarCoordinates(1, angle);
            }

            Assert.True(Complex.Abs(transformed[frequency] - naive) < 1e-9);
            Assert.True(Complex.Abs(inverse[frequency] - input[frequency]) < 1e-9);
        }

        var delta = FastFourierTransform.ForwardReal([1, 0, 0, 0]);
        Assert.All(delta, value => Assert.Equal(1, value.Real, 12));
        Assert.Equal([0, 1, 3, 5, 3], FastFourierTransform.Convolve([1, 2, 3], [0, 1, 1]).Select(value => Math.Round(value)).ToArray());
    }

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

    [Fact]
    public void ZTransform_EvaluatesSequencesAndUnitCircleResponse()
    {
        var value = ZTransform.Evaluate([1, 0.5], new Complex(2, 0));
        Assert.Equal(1.25, value.Real, 12);
        Assert.Equal(0, value.Imaginary, 12);

        var dc = ZTransform.FrequencyResponse([1], [1, -0.5], 0);
        Assert.Equal(2, dc.Real, 12);
        var nyquist = ZTransform.FrequencyResponse([1], [1, -0.5], Math.PI);
        Assert.Equal(2.0 / 3.0, nyquist.Real, 12);
    }

    [Fact]
    public void UncertaintyPrinciple_SatisfiesDiscreteSupportAndEntropicBounds()
    {
        Complex[] delta = [1, 0, 0, 0];
        Complex[] constant = [1, 1, 1, 1];

        Assert.Equal(4, UncertaintyPrinciple.SupportProduct(delta));
        Assert.Equal(4, UncertaintyPrinciple.SupportProduct(constant));
        Assert.Equal(Math.Log(4), UncertaintyPrinciple.EntropicSum(delta), 9);
        Assert.True(UncertaintyPrinciple.EntropicSum([1, 2, 0, -1]) >= Math.Log(4) - 1e-9);
    }

    [Fact]
    public void BasisPursuit_RecoversASparseMinimumL1Solution()
    {
        var recovered = BasisPursuit.Solve(
            [
                [1, 0, 0],
                [0, 1, 1],
            ],
            [2, 0]);

        Assert.Equal(2, recovered[0], 9);
        Assert.Equal(0, recovered[1], 9);
        Assert.Equal(0, recovered[2], 9);

        var underdetermined = BasisPursuit.Solve(
            [
                [1, 0, 1, 0],
                [0, 1, 0, 1],
            ],
            [1, 0]);
        Assert.Equal(1, underdetermined.Sum(Math.Abs), 9);
        Assert.Equal(1, underdetermined[0] + underdetermined[2], 9);
        Assert.Equal(0, underdetermined[1] + underdetermined[3], 9);
    }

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

    [Fact]
    public void ContinuousWaveletTransform_PeaksAtAnImpulseCenter()
    {
        double[] signal = [0, 0, 0, 0, 1, 0, 0, 0, 0];
        var center = ContinuousWaveletTransform.MexicanHat(signal, 4, 1);
        var offset = ContinuousWaveletTransform.MexicanHat(signal, 6, 1);

        Assert.True(center > 0.99);
        Assert.True(center > offset);
        Assert.True(ContinuousWaveletTransform.MexicanHat(signal, 4, 2) < center);
    }

    [Fact]
    public void AnalyticSignal_TurnsCosineIntoUnitEnvelope()
    {
        var signal = Enumerable.Range(0, 8)
            .Select(index => Math.Cos(2 * Math.PI * index / 8))
            .ToArray();
        var analytic = AnalyticSignal.Of(signal);

        for (var index = 0; index < signal.Length; index++)
        {
            Assert.Equal(signal[index], analytic[index].Real, 9);
            Assert.Equal(Math.Sin(2 * Math.PI * index / 8), analytic[index].Imaginary, 9);
            Assert.Equal(1, analytic[index].Magnitude, 9);
        }
    }
}
