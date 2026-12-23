using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class DoxasticLogicTests
{
    [Fact]
    public void DoxasticLogic_EvaluatesBeliefOverAccessibleWorlds()
    {

        bool[][] accessibility = [[false, true], [true, false]];
        bool[] valuation = [true, false];
        Assert.False(DoxasticLogic.Believes(accessibility, valuation, 0));
    }
}
