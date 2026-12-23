using DSAExperimentation.Domain.Science.Biology;

namespace DSAExperimentation.Tests.Domain.Science.Biology;

public sealed class CellAndGeneModelsTests
{
    [Fact]
    public void CellPhysiology_ComputesNernstPotentialAndLogisticStep()
    {
        var potassium = CellPhysiology.NernstPotentialMv(1, 37, outside: 5, inside: 140);
        Assert.InRange(potassium, -90, -88);
        var sodium = CellPhysiology.NernstPotentialMv(1, 37, outside: 145, inside: 12);
        Assert.True(sodium > 60);
        Assert.True(CellPhysiology.LogisticStep(10, 0.5, 100, 0.1) > 10);
    }

    [Fact]
    public void GeneRegulation_RepressilatorOscillatesAndHillRepressionWorks()
    {
        var state = new[] { true, false, false };
        var next = GeneRegulation.RepressilatorStep(state);
        Assert.Equal([true, false, true], next);
        Assert.Equal(1.0, GeneRegulation.HillRepression(2, 1, 1, 2), 12);
        Assert.True(GeneRegulation.HillRepression(2, 10, 1, 2) < 0.1);
    }
}
