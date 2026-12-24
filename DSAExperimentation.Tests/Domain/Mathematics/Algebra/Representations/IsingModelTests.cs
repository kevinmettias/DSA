using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class IsingModelTests
{
    [Fact]
    public void Ising_OneSiteMatchesCoshAndTanh()
    {
        var result = IsingModel.Solve(1, [], coupling: 0.0, field: 2.0, inverseTemperature: 0.5);

        Assert.Equal(2.0 * Math.Cosh(1.0), result.PartitionFunction, 9);
        Assert.Equal(Math.Tanh(1.0), result.Magnetization, 9);
    }

    // A ring of four spins near absolute zero is in one of its two ground states, of energy -4 and opposite magnetization.
    [Theory]
    [InlineData(200.0)]
    [InlineData(1e6)]
    public void Ising_InTheCold_IsInItsGroundStates(double inverseTemperature)
    {
        var ring = IsingModel.Solve(4, [(0, 1), (1, 2), (2, 3), (3, 0)], 1.0, 0.0, inverseTemperature);

        Assert.Equal(-4.0, ring.Energy, 9);
        Assert.Equal(0.0, ring.Magnetization, 9);
    }
}
