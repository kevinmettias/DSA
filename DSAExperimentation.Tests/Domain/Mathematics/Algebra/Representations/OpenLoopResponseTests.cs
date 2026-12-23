using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class OpenLoopResponseTests
{
    private static readonly TransferFunction FirstOrder = TransferFunction.Of([1], [1, 1]);

    [Fact]
    public void BodeAndNyquist_SampleTheFrequencyResponse()
    {
        var bode = OpenLoopResponse.Bode(FirstOrder, 1);
        Assert.Equal(Math.Sqrt(0.5), bode.Magnitude, 12);
        Assert.Equal(-3.010299956639812, bode.MagnitudeDb, 9);
        Assert.Equal(-45, bode.PhaseDegrees, 9);

        var point = OpenLoopResponse.NyquistPoint(FirstOrder, 1);
        Assert.Equal(0.5, point.Real, 12);
        Assert.Equal(-0.5, point.Imaginary, 12);
    }

    [Fact]
    public void NyquistEncirclements_CountsWindingAroundMinusOne()
    {
        Assert.Equal(0, OpenLoopResponse.NyquistEncirclements(FirstOrder));
        var unstablePlant = TransferFunction.Of([2], [-1, 1]);
        Assert.Equal(1, Math.Abs(OpenLoopResponse.NyquistEncirclements(unstablePlant)));
    }
}
