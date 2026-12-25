using DSAExperimentation.Transformations.LinearMaps.Krylov;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Krylov;

public sealed class DiagonalSolverTests
{
    [Fact]
    public void Solve_DividesByTheDiagonal()
    {
        double[] vector = [6, 6];
        new DiagonalSolver([2, -4]).Solve(vector, vector);

        Assert.Equal([3, -1.5], vector);
        Assert.Throws<ArgumentException>(() => new DiagonalSolver([1, 0]));
    }
}
