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
        Assert.Equal(-8, HuckelCycle.TotalEnergy(6, 6), 9);
    }

    // Benzene, the cyclopentadienyl anion, the cyclopropenyl and tropylium cations and the cyclooctatetraene dianion
    // are aromatic. Cyclobutadiene, the cyclopentadienyl cation, cyclooctatetraene and the cyclopropenyl anion are not.
    [Theory]
    [InlineData(6, 6, true)]
    [InlineData(5, 6, true)]
    [InlineData(3, 2, true)]
    [InlineData(7, 6, true)]
    [InlineData(8, 10, true)]
    [InlineData(4, 4, false)]
    [InlineData(5, 4, false)]
    [InlineData(8, 8, false)]
    [InlineData(3, 4, false)]
    public void HuckelRule_CountsElectronsAndNotAtoms(int atoms, int electrons, bool aromatic) =>
        Assert.Equal(aromatic, HuckelCycle.IsAromatic(atoms, electrons));

    // The rule says when the highest filled level is full: the next orbital then lies strictly above it.
    [Fact]
    public void HuckelRule_AgreesWithTheOrbitalEnergies()
    {
        for (var atoms = 3; atoms <= 12; atoms++)
        {
            var energies = HuckelCycle.Energies(atoms);

            for (var pairs = 1; pairs < atoms; pairs++)
            {
                Assert.Equal(energies[pairs] - energies[pairs - 1] > 1e-9, HuckelCycle.IsAromatic(atoms, 2 * pairs));
            }

            Assert.False(HuckelCycle.IsAromatic(atoms, 2 * atoms));
        }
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
