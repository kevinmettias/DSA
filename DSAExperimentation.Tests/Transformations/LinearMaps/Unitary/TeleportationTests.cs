using DSAExperimentation.Transformations.LinearMaps.Channels;
using DSAExperimentation.Transformations.LinearMaps.Unitary;
using DSAExperimentation.Values.Numbers.ComplexNumbers;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Unitary;

public sealed class TeleportationTests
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
}
