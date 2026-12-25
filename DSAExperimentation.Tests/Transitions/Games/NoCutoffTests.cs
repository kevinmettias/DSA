using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Tests.Transitions.Games;

public sealed partial class NoCutoffTests
{
    [Fact]
    public void IsCutoff_EvenWhenAlphaPassesBeta_IsNever() =>
        Assert.False(NoCutoff<int>.IsCutoff(3, 2));
}
