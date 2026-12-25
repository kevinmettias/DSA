using DSAExperimentation.Transformations.LinearMaps.Krylov;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Krylov;

public sealed class IdentitySolverTests
{
    [Fact]
    public void Solve_ChangesNothing()
    {
        var solution = new double[2];
        new IdentitySolver(2).Solve([1.0, 2.0], solution);

        Assert.Equal([1.0, 2.0], solution);
        Assert.Equal(2, new IdentitySolver(2).Size);
    }
}
