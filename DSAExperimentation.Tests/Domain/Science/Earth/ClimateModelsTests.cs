using DSAExperimentation.Domain.Science.Earth;

namespace DSAExperimentation.Tests.Domain.Science.Earth;

public sealed class ClimateModelsTests
{
    [Fact]
    public void EnergyBalanceClimate_MatchesEarthLikeEquilibriumAndCo2Forcing()
    {
        var temperature = EnergyBalanceClimate.EquilibriumTemperature(0.3);
        Assert.InRange(temperature, 254, 256);
        Assert.Equal(0, EnergyBalanceClimate.CarbonDioxideForcing(278), 12);
        Assert.InRange(EnergyBalanceClimate.CarbonDioxideForcing(556), 3.6, 3.8);
        Assert.Throws<ArgumentOutOfRangeException>(() => EnergyBalanceClimate.EquilibriumTemperature(1.0));
    }
}
