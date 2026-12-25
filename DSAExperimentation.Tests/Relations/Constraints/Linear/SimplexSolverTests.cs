using DSAExperimentation.Relations.Constraints.Linear;

namespace DSAExperimentation.Tests.Relations.Constraints.Linear;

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

    // Both goods fill the same unit of the only constraint and the second is worth twice as much, so the optimum
    // makes one of the second. After the last pivot both columns are unit columns, but only one is in the basis.
    [Fact]
    public void Maximize_ANonbasicColumnThatLooksLikeAUnitColumn_IsZeroInTheSolution()
    {
        var result = SimplexSolver.Maximize([[1, 1]], [1], [1, 2]);

        Assert.Equal(2.0, result.Objective, 9);
        Assert.Equal([0.0, 1.0], result.Primal);
    }

    [Fact]
    public void Maximize_RandomPrograms_ReturnsAFeasiblePointWorthTheObjective()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 500; round++)
        {
            var variables = random.Next(1, 5);
            var constraints = Enumerable.Range(0, random.Next(1, 5))
                .Select(_ => Enumerable.Range(0, variables).Select(_ => (double)random.Next(1, 4)).ToArray()).ToArray();
            var bounds = constraints.Select(_ => (double)random.Next(0, 6)).ToArray();
            var objective = Enumerable.Range(0, variables).Select(_ => (double)random.Next(-2, 5)).ToArray();
            var result = SimplexSolver.Maximize(constraints, bounds, objective);

            Assert.All(result.Primal, value => Assert.True(value >= -1e-9));
            Assert.All(
                constraints.Zip(bounds),
                pair => Assert.True(pair.First.Zip(result.Primal, (left, right) => left * right).Sum() <= pair.Second + 1e-9));
            Assert.Equal(result.Objective, objective.Zip(result.Primal, (left, right) => left * right).Sum(), 9);
            Assert.Equal(result.Objective, bounds.Zip(result.Dual, (left, right) => left * right).Sum(), 9);
        }
    }

    // With the lowest entering column but the first of the tied rows leaving, the
    // basis of this program comes round again after seven pivots. Bland's rule breaks both ties by index.
    [Fact(Timeout = 10_000)]
    public async Task Maximize_AProgramWhoseTiedRowsCycle_Ends()
    {
        var result = await Task.Run(() => SimplexSolver.Maximize(
            [[-4, -3, 1, 3, 3], [-5, -2, -2, 1, 0], [2, 3, 2, 6, -6], [1, 1, 1, 1, 1]],
            [0, 0, 0, 1],
            [3, 6, -2, 1, -4]));

        Assert.Equal(8.0 / 3.0, result.Objective, 9);
    }
}
