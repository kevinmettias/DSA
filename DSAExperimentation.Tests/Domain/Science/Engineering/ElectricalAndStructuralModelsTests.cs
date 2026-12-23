using DSAExperimentation.Domain.Science.Engineering;

namespace DSAExperimentation.Tests.Domain.Science.Engineering;

public sealed class ElectricalAndStructuralModelsTests
{
    [Fact]
    public void ElectricalPowerModels_ComputeTransferAndPathLoss()
    {
        Assert.Equal(0.5, ElectricalPowerModels.PowerTransfer(1, 1, 1, Math.PI / 6), 12);
        var pathLoss = ElectricalPowerModels.FreeSpacePathLossDb(1, 2.4e9);
        Assert.InRange(pathLoss, 40, 40.1);
        Assert.Throws<ArgumentOutOfRangeException>(() => ElectricalPowerModels.PowerTransfer(1, 1, 0, 0));
    }

    [Fact]
    public void StructuralModels_ComputeBarStiffnessAndCantileverDeflection()
    {
        var stiffness = StructuralModels.BarStiffness(100, 2);
        Assert.Equal(50, stiffness[0][0], 12);
        Assert.Equal(-50, stiffness[0][1], 12);
        Assert.Equal(-50, stiffness[1][0], 12);
        Assert.Equal(50, stiffness[1][1], 12);

        Assert.Equal(1.0 / 9.0, StructuralModels.CantileverTipDeflection(1, 1, 3, 1), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => StructuralModels.CantileverTipDeflection(1, 0, 1, 1));
    }
}
