using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class ControlSystemsTests
{
    private static readonly TransferFunction FirstOrder = TransferFunction.Of([1], [1, 1]);

    [Fact]
    public void TransferFunction_HasExpectedDcGainPoleAndStability()
    {
        Assert.Equal(1, FirstOrder.DcGain, 12);
        Assert.True(FirstOrder.IsStable);
        Assert.Equal(new Complex(-1, 0), FirstOrder.Poles[0]);
        Assert.False(TransferFunction.Of([1], [-1, 1]).IsStable);
    }

    [Fact]
    public void SeriesAndFeedback_ComposeTransferFunctions()
    {
        var closedLoop = TransferFunction.NegativeFeedback(FirstOrder, TransferFunction.Of([1], [1]));

        Assert.Equal(0.5, closedLoop.DcGain, 12);
        Assert.Equal(-2, closedLoop.Poles[0].Real, 12);
    }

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

    [Fact]
    public void StateSpaceModel_StepsAndChecksControllabilityAndObservability()
    {
        var model = new StateSpaceModel(
            [[0, 1], [-2, -3]],
            [[0], [1]],
            [[1, 0]],
            [[0]]);

        var (nextState, output) = model.Step([1, 2], [0]);
        Assert.Equal([2, -8], nextState);
        Assert.Equal([1], output);
        Assert.True(model.IsControllable());
        Assert.True(model.IsObservable());

        var hidden = new StateSpaceModel(
            [[1, 0], [0, 2]],
            [[1], [0]],
            [[1, 0]],
            [[0]]);
        Assert.False(hidden.IsControllable());
        Assert.False(hidden.IsObservable());
    }

    [Fact]
    public void PolynomialRoots_FindCubicAndQuarticRootsNumerically()
    {
        // (s+1)(s+2)(s+3) = s^3 + 6s^2 + 11s + 6
        var cubic = PolynomialRoots.Of([6, 11, 6, 1])
            .OrderBy(root => root.Real)
            .ToArray();
        Assert.Equal(-3, cubic[0].Real, 8);
        Assert.Equal(-2, cubic[1].Real, 8);
        Assert.Equal(-1, cubic[2].Real, 8);

        // (s^2 + 1)(s + 2) = s^3 + 2s^2 + s + 2
        var mixed = PolynomialRoots.Of([2, 1, 2, 1]);
        Assert.Contains(mixed, root => Math.Abs(root.Real + 2) < 1e-8 && Math.Abs(root.Imaginary) < 1e-8);
        Assert.Contains(mixed, root => Math.Abs(root.Real) < 1e-8 && Math.Abs(root.Imaginary - 1) < 1e-8);
        Assert.Contains(mixed, root => Math.Abs(root.Real) < 1e-8 && Math.Abs(root.Imaginary + 1) < 1e-8);
    }

    [Fact]
    public void KalmanFilter1D_PredictsAndUpdatesItsBelief()
    {
        var filter = new KalmanFilter1D(0, 1, 0.01, 0.1);
        filter.Predict();
        Assert.Equal(1.01, filter.Variance, 12);

        var gain = filter.Update(1.0);
        Assert.Equal(1.01 / 1.11, gain, 12);
        Assert.Equal(1.01 / 1.11, filter.Estimate, 12);
        Assert.Equal(0.101 / 1.11, filter.Variance, 12);

        var steady = new KalmanFilter1D(0, 1, 0.01, 0.1);
        for (var step = 0; step < 100; step++)
        {
            steady.Predict();
            steady.Update(5.0);
        }

        Assert.True(steady.Estimate > 4.5);
        Assert.True(steady.Variance < 0.05);
    }
}
