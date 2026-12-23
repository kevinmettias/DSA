using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class CommunicationChannelsTests
{
    [Fact]
    public void ChannelModels_AreStochasticTransitionMatrices()
    {
        var bsc = CommunicationChannels.BinarySymmetric(0.1);
        var bec = CommunicationChannels.BinaryErasure(0.2);
        var awgn = CommunicationChannels.AwgnQuantizedTransition([-1.0, 1.0], [-2.0, 0.0, 2.0], 0.5);

        Assert.True(CommunicationChannels.IsStochastic(bsc));
        Assert.True(CommunicationChannels.IsStochastic(bec));
        Assert.True(CommunicationChannels.IsStochastic(awgn));
        Assert.Equal(0.9, bsc[0][0], 12);
        Assert.Equal(0.1, bsc[0][1], 12);
        Assert.Equal(0.2, bec[0][2], 12);
        Assert.Equal(3, bec[0].Length);
        Assert.Equal(0, bec[0][1], 12);
        Assert.Equal(0.5, CommunicationChannels.AwgnCapacity(1), 12);
    }
}
