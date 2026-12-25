using DSAExperimentation.Relations.Graphs.Laplacian;
using DSAExperimentation.Relations.Spaces.Lattices;
using DSAExperimentation.Transitions.VectorFields.Splitting;

namespace DSAExperimentation.Tests.Transitions.VectorFields.Splitting;

public sealed class MapMotionTests
{
    private const int Side = 50;
    private const double Spacing = 1.0 / (Side + 1);

    private static readonly GridLaplacian String = new(new LatticeBox([Side], wraps: false), Spacing);

    // A string held at both ends and let go from half a sine wave comes back after the time a wave needs to go up and down
    // it once: 2/speed.
    [Fact]
    public void Force_MakesAStringSwing()
    {
        const double Speed = 3;
        const int Steps = 1000;
        double[] shape = [.. Enumerable.Range(1, Side).Select(index => Math.Sin(Math.PI * index * Spacing))];
        var motion = new MapMotion<GridLaplacian>(String, Speed * Speed);
        var start = new PhasePoint(shape, new double[Side]);
        var half = SplitSteps.Integrate<Leapfrog, MapMotion<GridLaplacian>>(motion, start, 1 / Speed / Steps, Steps);
        var whole = SplitSteps.Integrate<Leapfrog, MapMotion<GridLaplacian>>(motion, half, 1 / Speed / Steps, Steps);

        Assert.All(shape.Zip(half.Position), pair => Assert.Equal(-pair.First, pair.Second, tolerance: 1e-5));
        Assert.All(shape.Zip(whole.Position), pair => Assert.Equal(pair.First, pair.Second, tolerance: 1e-5));
    }

    // Steps longer than a wave needs from cell to cell let the shortest waves grow without bound.
    [Theory]
    [InlineData(0.99, true)]
    [InlineData(1.01, false)]
    public void Force_AllowsStepsAsLongAsAWaveNeedsFromCellToCell(double share, bool isBounded)
    {
        double[] pluck = [.. Enumerable.Range(0, Side).Select(index => index == 20 ? 1.0 : 0.0)];
        var end = SplitSteps.Integrate<Leapfrog, MapMotion<GridLaplacian>>(new(String, 1), new(pluck, new double[Side]), share * Spacing, 2000);

        Assert.Equal(isBounded, end.Position.Max(Math.Abs) < 10);
    }
}
