using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ControlAnalysisTests
{
    private static readonly TransferFunction FirstOrder = TransferFunction.Of([1], [1, 1]);

    [Fact]
    public void BodeAndNyquist_SampleTheFrequencyResponse()
    {
        var bode = ControlAnalysis.Bode(FirstOrder, 1);
        Assert.Equal(Math.Sqrt(0.5), bode.Magnitude, 12);
        Assert.Equal(-3.010299956639812, bode.MagnitudeDb, 9);
        Assert.Equal(-45, bode.PhaseDegrees, 9);

        var point = ControlAnalysis.NyquistPoint(FirstOrder, 1);
        Assert.Equal(0.5, point.Real, 12);
        Assert.Equal(-0.5, point.Imaginary, 12);
    }

    [Fact]
    public void NyquistEncirclements_CountsWindingAroundMinusOne()
    {
        Assert.Equal(0, ControlAnalysis.NyquistEncirclements(FirstOrder));
        var unstablePlant = TransferFunction.Of([2], [-1, 1]);
        Assert.Equal(1, Math.Abs(ControlAnalysis.NyquistEncirclements(unstablePlant)));
    }

    [Fact]
    public void RootLocusPoles_MoveAlongTheGainLocus()
    {
        var openLoop = TransferFunction.Of([1], [0, 1, 1]);
        var repeated = ControlAnalysis.RootLocusPoles(openLoop, 0.25);
        Assert.Equal(-0.5, repeated[0].Real, 12);
        Assert.Equal(-0.5, repeated[1].Real, 12);

        var complex = ControlAnalysis.RootLocusPoles(openLoop, 1);
        Assert.Equal(-0.5, complex[0].Real, 12);
        Assert.Equal(Math.Sqrt(3) / 2, Math.Abs(complex[0].Imaginary), 12);
    }
}
