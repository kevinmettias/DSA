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
}
