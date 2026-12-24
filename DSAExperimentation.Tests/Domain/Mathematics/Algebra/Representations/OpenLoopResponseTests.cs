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

    // Counterclockwise turns are open-loop minus closed-loop right half-plane poles. By Routh's array
    // K/(s(s+1)(s+2)) has two unstable closed-loop poles exactly when K > 6, and K/(s+1)^3 when K > 8.
    [Theory]
    [InlineData(5.0, 0)]
    [InlineData(7.0, -2)]
    public void NyquistEncirclements_IndentsAroundAnIntegrator(double gain, int expected) =>
        Assert.Equal(expected, OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([gain], [0, 2, 3, 1])));

    [Theory]
    [InlineData(1e-6)]
    [InlineData(1.0)]
    [InlineData(1e6)]
    public void NyquistEncirclements_DoesNotDependOnTheTimeScale(double time)
    {
        double[] denominator = [1, 3 * time, 3 * time * time, time * time * time];

        Assert.Equal(-2, OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([10], denominator)));
        Assert.Equal(0, OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([7], denominator)));
        Assert.Equal(1, OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([2], [-1, time])));
    }

    // Both characteristic polynomials are chosen by their roots and the numerator is their difference.
    [Fact]
    public void NyquistEncirclements_MatchesTheArgumentPrincipleForChosenPoles()
    {
        double[][] quartics =
        [
            Expand([1, 1], [2, 1], [1, 0.02, 1]),
            Expand([-1, 1], [3, 1], [5, 2, 1]),
            Expand([-0.5, 1], [-4, 1], [2, -0.01, 1]),
            Expand([4, 1], [0.001, 1], [9, -3, 1]),
        ];
        int[] rightHalfPlaneRoots = [0, 1, 4, 2];

        for (var open = 0; open < quartics.Length; open++)
        {
            for (var closed = 0; closed < quartics.Length; closed++)
            {
                double[] numerator = [.. quartics[closed].Zip(quartics[open], (first, second) => first - second)];
                var loop = TransferFunction.Of(numerator, quartics[open]);

                Assert.Equal(
                    rightHalfPlaneRoots[open] - rightHalfPlaneRoots[closed],
                    OpenLoopResponse.NyquistEncirclements(loop));
            }
        }
    }

    // 1/s^2 closes to s^2 + 1, whose curve runs through -1; s is improper; -1 stays at -1.
    [Fact]
    public void NyquistEncirclements_RefusesACurveWithoutAWindingNumber()
    {
        Assert.Throws<InvalidOperationException>(
            () => OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([1], [0, 0, 1])));
        Assert.Throws<InvalidOperationException>(
            () => OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([-1], [1])));
        Assert.Throws<ArgumentException>(
            () => OpenLoopResponse.NyquistEncirclements(TransferFunction.Of([0, 1], [1])));
    }

    private static double[] Expand(params double[][] factors)
    {
        double[] product = [1];

        foreach (var factor in factors)
        {
            var next = new double[product.Length + factor.Length - 1];
            for (var first = 0; first < product.Length; first++)
            {
                for (var second = 0; second < factor.Length; second++)
                {
                    next[first + second] += product[first] * factor[second];
                }
            }

            product = next;
        }

        return product;
    }
}
