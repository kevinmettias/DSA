using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// Solid-state witnesses: tight-binding cycles match Bloch momenta, Ising partition sums and Jones
// polarization vectors.
public sealed class SolidStatePhysicsTests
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

    [Fact]
    public void Ising_OneSiteMatchesCoshAndTanh()
    {
        var result = IsingModel.Solve(1, [], coupling: 0.0, field: 2.0, inverseTemperature: 0.5);

        Assert.Equal(2.0 * Math.Cosh(1.0), result.PartitionFunction, 9);
        Assert.Equal(Math.Tanh(1.0), result.Magnetization, 9);
    }

    [Fact]
    public void Polarization_OrthogonalJonesVectorsHaveZeroInnerProduct()
    {
        var horizontal = Polarization.Linear(0.0);
        var vertical = Polarization.Linear(Math.PI / 2.0);

        Assert.Equal(1.0, QuantumMechanics.NormSquared(horizontal), 12);
        Assert.Equal(0.0, QuantumMechanics.InnerProduct(horizontal, vertical).Magnitude, 12);
        Assert.Equal(Complex.One, horizontal.First);
    }
}
