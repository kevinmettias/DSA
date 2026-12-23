using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class ParetoEfficiencyTests
{
    [Fact]
    public void ParetoEfficiency_FindsTheFrontier()
    {
        Assert.Equal([0, 2], ParetoEfficiency.Frontier([[2.0, 2.0], [1.0, 1.0], [3.0, 1.0]]));
    }
}
