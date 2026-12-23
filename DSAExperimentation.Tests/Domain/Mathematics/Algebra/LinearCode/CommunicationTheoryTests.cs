using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.LinearCode;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.LinearCode;

public sealed class CommunicationTheoryTests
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

    [Fact]
    public void MatchedFilter_CorrelatesAndDetectsTheTemplate()
    {
        double[] template = [1, -1, 1];
        double[] received = [1, -1, 1];

        Assert.Equal(3, MatchedFilter.Correlate(received, template), 12);
        Assert.True(MatchedFilter.Detect(received, template, 2));
        Assert.False(MatchedFilter.Detect([-1, 1, -1], template, 0));
        Assert.Equal(6, MatchedFilter.OutputSnr(3, 1), 12);
    }

    [Fact]
    public void Detection_UsesLikelihoodsAndPriors()
    {
        Assert.Equal(1, Detection.MaximumLikelihood(0.2, 0.3));
        Assert.Equal(0, Detection.MaximumLikelihood(0.4, 0.1));
        Assert.Equal(0, Detection.MaximumAposteriori(0.2, 0.4, 0.3));
        Assert.Equal(1, Detection.MaximumAposteriori(0.8, 0.4, 0.3));
        Assert.True(Detection.NeymanPearson(4, 2));
        Assert.False(Detection.NeymanPearson(1, 2));
    }

    [Fact]
    public void WalshCodes_AreOrthogonalAndSeparateCdmaUsers()
    {
        var hadamard = WalshCodes.Hadamard(4);
        Assert.True(WalshCodes.IsOrthogonal(hadamard));

        var userOne = WalshCodes.Spread(hadamard[0], [0, 1]);
        var userTwo = WalshCodes.Spread(hadamard[1], [1, 1]);
        var superposed = userOne.Zip(userTwo, (first, second) => first + second).ToArray();

        Assert.Equal([0, 1], WalshCodes.Despread(hadamard[0], superposed));
        Assert.Equal([1, 1], WalshCodes.Despread(hadamard[1], superposed));
        Assert.Equal([0, 1], WalshCodes.Despread(hadamard[0], userOne));
    }

    [Fact]
    public void Ofdm_RoundTripsSubcarriersThroughFft()
    {
        Complex[] subcarriers = [1, 2 + 1 * Complex.ImaginaryOne, -1, 0.5];
        var samples = Ofdm.Modulate(subcarriers);
        var recovered = Ofdm.Demodulate(samples);

        for (var index = 0; index < subcarriers.Length; index++)
        {
            Assert.True(Complex.Abs(recovered[index] - subcarriers[index]) < 1e-9);
        }
    }
}
