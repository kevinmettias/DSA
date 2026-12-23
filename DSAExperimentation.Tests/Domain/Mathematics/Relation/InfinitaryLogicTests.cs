using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class InfinitaryLogicTests
{
    [Fact]
    public void InfinitaryLogic_ConjoinsAndAppliesOmegaRule()
    {

        Assert.True(InfinitaryLogic.CountableConjunction([true, true]));
        Assert.False(InfinitaryLogic.CountableConjunction([true, false]));
        Assert.True(InfinitaryLogic.OmegaRule([true, true], true));
        Assert.False(InfinitaryLogic.OmegaRule([true, true], false));
    }
}
