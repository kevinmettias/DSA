using DSAExperimentation.Domain.Science.Astronomy;

namespace DSAExperimentation.Tests.Domain.Science.Astronomy;

// Astronomy relations: Kepler, orbital speed, Hubble's law and stellar luminosity.
public sealed class AstronomyTests
{
    [Fact]
    public void AstronomyFacts_MatchKnownRelations()
    {
        Assert.Equal(1.0, AstronomyFacts.KeplerPeriodYears(1.0, 1.0), 12);
        Assert.InRange(AstronomyFacts.KeplerPeriodYears(1.524, 1.0), 1.87, 1.89);
        Assert.InRange(AstronomyFacts.EarthOrbitalSpeed(), 29_700.0, 29_900.0);
        Assert.Equal(700.0, AstronomyFacts.HubbleRecessionSpeed(10.0), 12);
        Assert.True(AstronomyFacts.Luminosity(1.0, 1000.0) > 0.0);
    }
}
