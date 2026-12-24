using DSAExperimentation.Algorithms.Matrices.Krylov;

namespace DSAExperimentation.Tests.Algorithms.Matrices.Krylov;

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
