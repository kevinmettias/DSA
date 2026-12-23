using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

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
}
