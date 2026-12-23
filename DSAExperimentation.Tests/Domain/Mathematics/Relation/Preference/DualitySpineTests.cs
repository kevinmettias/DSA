using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class DualitySpineTests
{
    [Fact]
    public void DualitySpine_MatchesTheConjugates()
    {
        Assert.Equal(2.0, DualitySpine.ProfitFromQuadraticCost(2.0), 12);
        Assert.Equal(6.0, DualitySpine.Expenditure(3.0, 2.0), 12);
        Assert.Equal(1.0, DualitySpine.SupportFunction([(0, 0), (1, 0), (0, 1)], 1, 1), 12);
    }
}
