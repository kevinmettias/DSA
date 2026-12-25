using DSAExperimentation.Relations.Structures;

namespace DSAExperimentation.Tests.Relations.Structures;

public sealed class IndependenceFriendlyLogicTests
{
    [Fact]
    public void IndependenceFriendlyLogic_DistinguishesIndependentQuantifiers()
    {

        Assert.True(IndependenceFriendlyLogic.ExistsForall(false, (x, y) => x == y, 3));
        Assert.False(IndependenceFriendlyLogic.ExistsForall(true, (x, y) => x == y, 3));
    }
}
