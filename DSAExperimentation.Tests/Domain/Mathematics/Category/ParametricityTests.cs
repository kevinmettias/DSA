using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class ParametricityTests
{
    [Fact]
    public void Parametricity_OnlyIdentityPreservesEveryRelation()
    {
        Assert.True(Parametricity.PreservesAllRelations(x => x, 2));
        Assert.False(Parametricity.PreservesAllRelations(x => 1 - x, 2));
    }
}
