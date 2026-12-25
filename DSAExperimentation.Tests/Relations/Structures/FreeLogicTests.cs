using DSAExperimentation.Relations.Structures;

namespace DSAExperimentation.Tests.Relations.Structures;

public sealed class FreeLogicTests
{
    [Fact]
    public void FreeLogic_UniversalImpliesExistentialOnlyOnNonemptyDomain()
    {

        Assert.False(FreeLogic.UniversalImpliesExistential(0, _ => true));
        Assert.True(FreeLogic.UniversalImpliesExistential(1, _ => true));
    }
}
