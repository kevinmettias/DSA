using DSAExperimentation.Domain.Science.Economics;

namespace DSAExperimentation.Tests.Domain.Science.Economics;

public sealed class KeynesianMultiplierTests
{
    [Fact]
    public void KeynesianMultiplier_MatchesItsClosedForm()
    {
        Assert.Equal(200.0, KeynesianMultiplier.Output(100.0, 0.5), 12);
        Assert.Equal(2.0, KeynesianMultiplier.Multiplier(0.5), 12);
    }
}
