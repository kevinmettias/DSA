using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class FreeLogicTests
{
    [Fact]
    public void FreeLogic_UniversalImpliesExistentialOnlyOnNonemptyDomain()
    {

        Assert.False(FreeLogic.UniversalImpliesExistential(0, _ => true));
        Assert.True(FreeLogic.UniversalImpliesExistential(1, _ => true));
    }
}
