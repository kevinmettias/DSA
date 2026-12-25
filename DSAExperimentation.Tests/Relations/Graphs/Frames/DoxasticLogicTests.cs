using DSAExperimentation.Relations.Graphs.Frames;

namespace DSAExperimentation.Tests.Relations.Graphs.Frames;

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
