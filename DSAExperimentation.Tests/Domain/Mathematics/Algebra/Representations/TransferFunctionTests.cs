using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class TransferFunctionTests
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

    // Coefficients ascend. The expected answers come from the factored denominators.
    [Theory]
    [InlineData(false, 15.0, 3.0, 5.0, 1.0)] // (s^2 + 3)(s + 5): poles on the imaginary axis
    [InlineData(true, 1.0, 1e9, 1.0)] // two negative real poles, near -1e9 and -1e-9
    [InlineData(true, 1.0, 10.0, 45.0, 120.0, 210.0, 252.0, 210.0, 120.0, 45.0, 10.0, 1.0)] // (s + 1)^10
    [InlineData(false, 8.0, 2.0, 1.0, 1.0)] // Routh: 1 * 2 < 8
    [InlineData(true, 6.0, 11.0, 6.0, 1.0)] // (s + 1)(s + 2)(s + 3)
    [InlineData(true, -6.0, -11.0, -6.0, -1.0)] // the same poles with every sign flipped
    [InlineData(false, 0.0, 1.0, 1.0)] // s(s + 1): a pole at the origin
    [InlineData(false, 4.0, 0.0, 5.0, 0.0, 1.0)] // (s^2 + 1)(s^2 + 4)
    [InlineData(true, 5.0)] // no poles
    public void IsStable_IsDecidedWithoutRootRounding(bool expected, params double[] denominator) =>
        Assert.Equal(expected, TransferFunction.Of([1], denominator).IsStable);

    [Fact]
    public void Poles_KeepTheSmallRootOfAWidelySplitQuadratic()
    {
        var poles = TransferFunction.Of([1], [1, 1e9, 1]).Poles.Select(pole => pole.Real).Order().ToArray();

        Assert.Equal(1, poles[0] / -1e9, 12);
        Assert.Equal(1, poles[1] / -1e-9, 12);
    }
}
