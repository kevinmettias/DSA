using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class NashEquilibriumTests
{
    [Fact]
    public void NashEquilibrium_ExistsInPureStrategiesOnlyForCoordination()
    {
        double[,] coordination = { { 1, 0 }, { 0, 1 } };
        Assert.True(NashEquilibrium.HasPureNash(coordination, coordination));
        double[,] penniesRow = { { 1, -1 }, { -1, 1 } };
        double[,] penniesColumn = { { -1, 1 }, { 1, -1 } };
        Assert.False(NashEquilibrium.HasPureNash(penniesRow, penniesColumn));
    }
}
