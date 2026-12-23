using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class RiceReductionTests
{
    [Fact]
    public void RiceReduction_MapsHaltingBitToNontrivialProperty()
    {
        var reduction = new RiceReduction(propertyOnHalting: true, propertyOnDiverging: false);

        Assert.True(reduction.IsNontrivial);
        Assert.True(reduction.DecidesProperty(halts: true));
        Assert.False(reduction.DecidesProperty(halts: false));
    }
}
