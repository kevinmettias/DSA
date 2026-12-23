using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class SolowModelTests
{
    [Fact]
    public void SolowModel_ReachesItsSteadyState()
    {
        var steadyState = SolowModel.SteadyState(0.2, 0.1, 0.5);
        Assert.Equal(4.0, steadyState, 12);
        Assert.Equal(steadyState, SolowModel.NextCapital(steadyState, 0.2, 0.1, 0.5), 12);
    }
}
