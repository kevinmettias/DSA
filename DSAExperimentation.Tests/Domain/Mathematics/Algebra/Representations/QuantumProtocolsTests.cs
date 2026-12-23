using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class QuantumProtocolsTests
{
    [Fact]
    public void Teleportation_RecoversTheInputInEveryMeasurementBranch()
    {
        Complex[] input = [new(0.6, 0), new(0, 0.8)];
        var branches = Teleportation.AllOutcomes(input);

        Assert.Equal(4, branches.Length);
        foreach (var branch in branches)
        {
            Assert.Equal(1, branch[0].SquaredMagnitude + branch[1].SquaredMagnitude, 9);
            Assert.Equal(1, DensityMatrix.PureFidelity(input, branch), 9);
        }
    }

    [Fact]
    public void SuperdenseCoding_RoundTripsTwoBits()
    {
        for (var first = 0; first < 2; first++)
        {
            for (var second = 0; second < 2; second++)
            {
                Assert.Equal((first, second), SuperdenseCoding.RoundTrip(first, second));
            }
        }
    }

    [Fact]
    public void PhaseEstimation_PeaksAtTheNearestPhaseBits()
    {
        var exactQuarter = QuantumPhaseEstimation.Run(0.25, 0.0, precisionBits: 3);
        Assert.Equal(2, QuantumPhaseEstimation.PeakedOutcome(exactQuarter, 3));

        var threeQuarters = QuantumPhaseEstimation.Run(0.75, 0.0, precisionBits: 4);
        Assert.Equal(12, QuantumPhaseEstimation.PeakedOutcome(threeQuarters, 4));

        var secondEigenstate = QuantumPhaseEstimation.Run(0.0, 0.125, precisionBits: 4, eigenstate: 1);
        Assert.Equal(2, QuantumPhaseEstimation.PeakedOutcome(secondEigenstate, 4));
    }
}
