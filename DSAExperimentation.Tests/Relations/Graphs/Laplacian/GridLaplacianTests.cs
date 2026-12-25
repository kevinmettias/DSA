using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Transformations.LinearMaps.Krylov;

namespace DSAExperimentation.Tests.Relations.Graphs.Laplacian;

public sealed class GridLaplacianTests
{
    // Differences are exact for a square: -Δ(x² + y²) = -4 at every cell with all its neighbors.
    [Fact]
    public void Apply_IsExactForASquare()
    {
        var box = new LatticeBox([5, 6], wraps: false);
        const double Spacing = 0.5;
        var function = Enumerable.Range(0, box.CellCount).Select(box.PointOf)
            .Select(point => Spacing * Spacing * ((point.Coordinate(0) * point.Coordinate(0)) + (point.Coordinate(1) * point.Coordinate(1)))).ToArray();
        var image = new double[box.CellCount];
        new GridLaplacian(box, Spacing).Apply(function, image);

        Assert.All(
            Enumerable.Range(0, box.CellCount).Where(cell => box.PointOf(cell) is var point && point.Coordinate(0) is > 0 and < 4 && point.Coordinate(1) is > 0 and < 5),
            cell => Assert.Equal(-4, image[cell], 12));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void Apply_SendsAConstantToZeroWhereNothingIsHeld(bool wraps, bool heldAtTheEdge)
    {
        var box = new LatticeBox([4, 3, 5], wraps);
        var image = new double[box.CellCount];
        new GridLaplacian(box, 0.1, heldAtTheEdge).Apply(Enumerable.Repeat(7.0, box.CellCount).ToArray(), image);

        Assert.All(image, value => Assert.Equal(0, value));
    }

    // -Δu = 2π² sin(πx) sin(πy) on the unit square, u = 0 around it, has the solution sin(πx) sin(πy). Halving the
    // spacing quarters the error.
    [Fact]
    public void Apply_GivesPoissonsEquationWithAnErrorOfTheSquareOfTheSpacing()
    {
        double ErrorOf(int side)
        {
            var box = new LatticeBox([side, side], wraps: false);
            var spacing = 1.0 / (side + 1);
            var exact = Enumerable.Range(0, box.CellCount).Select(box.PointOf)
                .Select(point => Math.Sin(Math.PI * spacing * (point.Coordinate(0) + 1)) * Math.Sin(Math.PI * spacing * (point.Coordinate(1) + 1))).ToArray();
            var solution = ConjugateGradient.Solve(new GridLaplacian(box, spacing), exact.Select(value => 2 * Math.PI * Math.PI * value).ToArray());

            Assert.True(solution.HasConverged);
            return solution.Values.Zip(exact, (value, wanted) => Math.Abs(value - wanted)).Max();
        }

        Assert.Equal(4, ErrorOf(15) / ErrorOf(31), 1);
    }
}
