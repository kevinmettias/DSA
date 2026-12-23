using DSAExperimentation.Domain.Science.Astronomy;

namespace DSAExperimentation.Tests.Domain.Science.Astronomy;

public sealed class AstrophysicsModelsTests
{
    [Fact]
    public void AstrophysicsModels_MatchSolarAndHubbleBenchmarks()
    {
        var luminosity = AstrophysicsModels.Luminosity(6.96e8, 5778);
        Assert.InRange(luminosity, 3.7e26, 3.95e26);

        var peak = AstrophysicsModels.WienPeakWavelength(5778);
        Assert.InRange(peak, 500e-9, 502e-9);

        Assert.Equal(700, AstrophysicsModels.HubbleVelocity(10, 70), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => AstrophysicsModels.WienPeakWavelength(0));
    }
}
