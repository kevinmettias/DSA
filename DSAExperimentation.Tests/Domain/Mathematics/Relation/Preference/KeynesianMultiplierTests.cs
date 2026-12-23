using DSAExperimentation.Domain.Mathematics.Relation.Preference;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation.Preference;

public sealed class KeynesianMultiplierTests
{
    [Fact]
    public void KeynesianMultiplier_MatchesItsClosedForm()
    {
        Assert.Equal(200.0, KeynesianMultiplier.Output(100.0, 0.5), 12);
        Assert.Equal(2.0, KeynesianMultiplier.Multiplier(0.5), 12);
    }
}
