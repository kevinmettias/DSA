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

    // The expected utilities of the four lotteries written out in percent, for utilities that need not start at zero.
    [Fact]
    public void Preferences_AreThoseOfTheFourLotteries()
    {
        for (var nothing = -3; nothing <= 3; nothing++)
        {
            for (var one = -3; one <= 3; one++)
            {
                for (var five = -3; five <= 3; five++)
                {
                    var certain = AllaisParadox.PrefersCertaintyAboveGamble(one, five, nothing);
                    var gamble = AllaisParadox.PrefersTenPercentFiveMillion(one, five, nothing);

                    Assert.Equal(100 * one > (10 * five) + (89 * one) + nothing, certain);
                    Assert.Equal((10 * five) + (90 * nothing) > (11 * one) + (89 * nothing), gamble);
                    Assert.False(certain && gamble);
                }
            }
        }
    }
}
