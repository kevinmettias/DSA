using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DynamicLogicTests
{
    [Fact]
    public void DynamicLogic_EvaluatesBoxAndDiamond()
    {

        bool[][] accessibility = [[false, true], [true, false]];
        bool[] valuation = [true, false];
        Assert.True(DynamicLogic.Diamond(accessibility, valuation, 1));
        Assert.False(DynamicLogic.Box(accessibility, valuation, 0));
    }
}
