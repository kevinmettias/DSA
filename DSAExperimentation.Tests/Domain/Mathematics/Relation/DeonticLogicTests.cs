using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DeonticLogicTests
{
    [Fact]
    public void DeonticLogic_EvaluatesObligationOnASerialFrame()
    {

        bool[][] accessibility = [[false, true], [true, false]];
        bool[] valuation = [true, false];
        Assert.True(DeonticLogic.IsSerial(accessibility));
        Assert.False(DeonticLogic.Obligatory(accessibility, valuation, 0));
        Assert.True(DeonticLogic.Permitted(accessibility, valuation, 1));
    }
}
