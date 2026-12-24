using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class PcpVerifierTests
{
    [Fact]
    public void PcpVerifier_AcceptsValidColoringAndSamplesEdgeFraction()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (2, 0)];

        Assert.True(PcpVerifier.VerifyColoring([0, 1, 2], triangle, rounds: 20));
        Assert.False(PcpVerifier.VerifyColoring([0, 0, 0], triangle, rounds: 1));
        Assert.Equal(2.0 / 3.0, PcpVerifier.AcceptanceProbability([0, 1, 0], triangle), 12);
        Assert.Equal(1.0, PcpVerifier.AcceptanceProbability([0, 1, 2], triangle), 12);
    }

    // K4 needs four colours, so no proof over three can satisfy every edge.
    [Fact]
    public void VerifyColoring_AColourOutsideTheThree_IsRejected()
    {
        (int First, int Second)[] clique = [(0, 1), (0, 2), (0, 3), (1, 2), (1, 3), (2, 3)];

        Assert.False(PcpVerifier.VerifyColoring([0, 1, 2, 3], clique, rounds: 50));
        Assert.False(PcpVerifier.VerifyColoring([0, 1, 2, -1], clique, rounds: 50));
        Assert.Equal(0.5, PcpVerifier.AcceptanceProbability([0, 1, 2, 3], clique), 12);
    }
}
