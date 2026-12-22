using DSAExperimentation.Domain.Mathematics.Convexity;

namespace DSAExperimentation.Tests.Domain.Mathematics.Convexity;

// A small linear program max 2x+y subject to x+y<=4, x<=3, y<=3 has optimum 7 at x=3,y=1; the
// simplex tableau exposes dual variables satisfying b^T y = 7 and A^T y >= c, the strong-duality law.
public sealed class SimplexSolverTests
{
    private static readonly double[][] Constraints =
    [
        [1, 1],
        [1, 0],
        [0, 1],
    ];

    private static readonly double[] Bounds = [4, 3, 3];
    private static readonly double[] Objective = [2, 1];

    [Fact]
    public void SimplexSolver_SolvesTheSmallLP()
    {
        var result = SimplexSolver.Maximize(Constraints, Bounds, Objective);

        Assert.Equal(7.0, result.Objective, 9);
        Assert.Equal(3.0, result.Primal[0], 9);
        Assert.Equal(1.0, result.Primal[1], 9);
    }

    [Fact]
    public void SimplexSolver_ReturnsDualPricesSatisfyingStrongDuality()
    {
        var result = SimplexSolver.Maximize(Constraints, Bounds, Objective);
        var dualObjective = result.Dual.Zip(Bounds, (price, bound) => price * bound).Sum();

        Assert.Equal(result.Objective, dualObjective, 9);
        Assert.True(result.Dual.All(price => price >= -1e-9));

        for (var variable = 0; variable < Objective.Length; variable++)
        {
            var dualCover = Constraints.Select((row, index) => row[variable] * result.Dual[index]).Sum();
            Assert.True(dualCover >= Objective[variable] - 1e-9);
        }
    }
}
