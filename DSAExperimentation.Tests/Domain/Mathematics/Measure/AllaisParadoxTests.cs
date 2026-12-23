using DSAExperimentation.Domain.Mathematics.Measure;

namespace DSAExperimentation.Tests.Domain.Mathematics.Measure;

public sealed class AllaisParadoxTests
{
    [Fact]
    public void AllaisParadox_ExcludesBothPreferences()
    {
        Assert.True(AllaisParadox.PrefersCertaintyAboveGamble(1.0, 1.05));
        Assert.False(AllaisParadox.PrefersTenPercentFiveMillion(1.0, 1.05));
        Assert.True(AllaisParadox.PrefersTenPercentFiveMillion(1.0, 1.2));
        Assert.False(AllaisParadox.PrefersCertaintyAboveGamble(1.0, 1.2));

        foreach (var ratio in new[] { 0.5, 1.05, 1.1, 1.2, 2.0 })
        {
            Assert.False(
                AllaisParadox.PrefersCertaintyAboveGamble(1.0, ratio)
                && AllaisParadox.PrefersTenPercentFiveMillion(1.0, ratio));
        }
    }
}
