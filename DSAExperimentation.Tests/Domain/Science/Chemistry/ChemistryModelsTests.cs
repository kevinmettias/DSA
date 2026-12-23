using DSAExperimentation.Domain.Science.Chemistry;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

public sealed class ChemistryModelsTests
{
    [Fact]
    public void HuckelChain_MatchesEthyleneAndButadieneEnergies()
    {
        var ethylene = HuckelChain.Energies(2);
        Assert.Equal(-1, ethylene[0], 12);
        Assert.Equal(1, ethylene[1], 12);

        var butadiene = HuckelChain.Energies(4);
        Assert.Equal(-1.61803398875, butadiene[0], 8);
        Assert.Equal(-0.61803398875, butadiene[1], 8);
        Assert.Equal(0.61803398875, butadiene[2], 8);
        Assert.Equal(1.61803398875, butadiene[3], 8);
    }

    [Fact]
    public void HuckelCycle_MatchesBenzeneSpectrumAndAromaticityRule()
    {
        var benzene = HuckelCycle.Energies(6);
        Assert.Equal([-2, -1, -1, 1, 1, 2], benzene.Select(value => Math.Round(value, 9)).ToArray());
        Assert.True(HuckelCycle.IsAromatic(6));
        Assert.False(HuckelCycle.IsAromatic(4));
        Assert.Equal(-8, HuckelCycle.TotalEnergy(6, 6), 9);
    }

    [Fact]
    public void ChemicalKinetics_HalfLifeConcentrationAndArrheniusHold()
    {
        var halfLife = ChemicalKinetics.FirstOrderHalfLife(2.0);
        Assert.Equal(Math.Log(2) / 2, halfLife, 12);
        Assert.Equal(0.5, ChemicalKinetics.FirstOrderConcentration(1.0, 2.0, halfLife), 12);

        var low = ChemicalKinetics.ArrheniusRate(1e10, 50_000, 300);
        var high = ChemicalKinetics.ArrheniusRate(1e10, 50_000, 400);
        Assert.True(high > low);
        Assert.True(low > 0);
    }
}
