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
}
