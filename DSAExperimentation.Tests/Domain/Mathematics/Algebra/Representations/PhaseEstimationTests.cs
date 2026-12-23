using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class PhaseEstimationTests
{
[Fact]
    public void PhaseEstimation_PeaksAtTheNearestPhaseBits()
    {
        var exactQuarter = PhaseEstimation.Run(0.25, 0.0, precisionBits: 3);
        Assert.Equal(2, PhaseEstimation.PeakedOutcome(exactQuarter, 3));

        var threeQuarters = PhaseEstimation.Run(0.75, 0.0, precisionBits: 4);
        Assert.Equal(12, PhaseEstimation.PeakedOutcome(threeQuarters, 4));

        var secondEigenstate = PhaseEstimation.Run(0.0, 0.125, precisionBits: 4, eigenstate: 1);
        Assert.Equal(2, PhaseEstimation.PeakedOutcome(secondEigenstate, 4));
    }
}
