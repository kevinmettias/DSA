using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class IndependenceFriendlyLogicTests
{
    [Fact]
    public void IndependenceFriendlyLogic_DistinguishesIndependentQuantifiers()
    {

        Assert.True(IndependenceFriendlyLogic.ExistsForall(false, (x, y) => x == y, 3));
        Assert.False(IndependenceFriendlyLogic.ExistsForall(true, (x, y) => x == y, 3));
    }
}
