using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class RootLocusTests
{
    [Fact]
    public void RootLocusPoles_MoveAlongTheGainLocus()
    {
        var openLoop = TransferFunction.Of([1], [0, 1, 1]);
        var repeated = RootLocus.RootLocusPoles(openLoop, 0.25);
        Assert.Equal(-0.5, repeated[0].Real, 12);
        Assert.Equal(-0.5, repeated[1].Real, 12);

        var complex = RootLocus.RootLocusPoles(openLoop, 1);
        Assert.Equal(-0.5, complex[0].Real, 12);
        Assert.Equal(Math.Sqrt(3) / 2, Math.Abs(complex[0].Imaginary), 12);
    }
}
