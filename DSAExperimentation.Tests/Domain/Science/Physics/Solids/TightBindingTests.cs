using DSAExperimentation.Domain.Science.Physics.Solids;

namespace DSAExperimentation.Tests.Domain.Science.Physics.Solids;

public sealed class TightBindingTests
{
    [Fact]
    public void TightBinding_CycleSpectrumMatchesBlochMomenta()
    {
        (int From, int To)[] cycle = [(0, 1), (1, 2), (2, 3), (3, 0)];
        var tightBinding = TightBinding.Spectrum(4, cycle, hopping: 1.0, onsite: 0.0);
        double[] bloch =
        [
            BlochBand.ChainEnergy(0.0, 1.0, 0.0),
            BlochBand.ChainEnergy(Math.PI / 2.0, 1.0, 0.0),
            BlochBand.ChainEnergy(Math.PI, 1.0, 0.0),
            BlochBand.ChainEnergy(3.0 * Math.PI / 2.0, 1.0, 0.0),
        ];

        Array.Sort(bloch);
        for (var index = 0; index < 4; index++)
        {
            Assert.Equal(bloch[index], tightBinding[index], 9);
        }
    }

    // Two sites joined twice hop twice as easily, and a bond from a site to itself joins nothing.
    [Fact]
    public void Hamiltonian_CountsEachBondBothWays()
    {
        double[,] expected = { { 3, -4, 0 }, { -4, 3, -2 }, { 0, -2, 3 } };

        Assert.Equal(expected, TightBinding.Hamiltonian(3, [(0, 1), (1, 0), (2, 1), (2, 2)], hopping: 2, onsite: 3));
        Assert.Throws<ArgumentException>(() => TightBinding.Hamiltonian(3, [(0, 3)], hopping: 2, onsite: 3));
    }
}
