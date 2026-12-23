using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Harmonic;

public sealed class AnalyticSignalTests
{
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
