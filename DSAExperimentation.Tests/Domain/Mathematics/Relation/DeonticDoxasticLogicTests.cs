using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DeonticDoxasticLogicTests
{
    [Fact]
    public void DeonticDoxasticLogic_EvaluatesSerialAndDoxasticFrames()
    {

        bool[][] accessibility = [[false, true], [true, false]];
        bool[] valuation = [true, false];
        Assert.True(DeonticDoxasticLogic.IsSerial(accessibility));
        Assert.False(DeonticDoxasticLogic.Obligatory(accessibility, valuation, 0));
        Assert.True(DeonticDoxasticLogic.Permitted(accessibility, valuation, 1));
        Assert.False(DeonticDoxasticLogic.Believes(accessibility, valuation, 0));
    }
}
