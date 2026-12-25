using DSAExperimentation.Transformations.RealFunctions.Roots;

namespace DSAExperimentation.Tests.Transformations.RealFunctions.Roots;

public sealed class NewtonSystemTests
{
    // Where Rosenbrock's curved valley is lowest, from the place he started from in 1960.
    [Fact]
    public void Solve_FindsTheBottomOfRosenbrocksValley()
    {
        var root = NewtonSystem.Solve(
            point => [10 * (point[1] - (point[0] * point[0])), 1 - point[0]],
            point => new[,] { { -20 * point[0], 10 }, { -1, 0 } },
            [-1.2, 1]);

        Assert.True(root.HasConverged);
        Assert.Equal(1, root.Values[0], 12);
        Assert.Equal(1, root.Values[1], 12);
        Assert.InRange(root.Steps, 1, 20);
    }

    // x² + y² = 4 and e^x + y = 1, with derivatives by differences.
    [Fact]
    public void Solve_WithoutDerivativesFindsWhereACurveMeetsACircle()
    {
        var root = NewtonSystem.Solve(point => [(point[0] * point[0]) + (point[1] * point[1]) - 4, Math.Exp(point[0]) + point[1] - 1], [1.0, -1.7]);

        Assert.True(root.HasConverged);
        Assert.Equal(1.004168738474, root.Values[0], 9);
        Assert.Equal(-1.729637287332, root.Values[1], 9);
        Assert.True(root.Residual < 1e-12);
    }

    // Whole steps run away on the arctangent from 3; halved until the value falls, they do not.
    [Fact]
    public void Solve_ShortensAStepThatWouldRunAway()
    {
        var root = NewtonSystem.Solve(point => [Math.Atan(point[0])], point => new[,] { { 1 / (1 + (point[0] * point[0])) } }, [3.0]);

        Assert.True(root.HasConverged);
        Assert.Equal(0, root.Values[0], 12);
    }

    [Fact]
    public void Solve_SaysWhenItFindsNoRoot()
    {
        var withoutRoot = NewtonSystem.Solve(point => [(point[0] * point[0]) + 1], [2.0]);
        var flat = NewtonSystem.Solve(_ => [1.0], _ => new double[1, 1], [2.0]);

        Assert.False(withoutRoot.HasConverged);
        Assert.True(withoutRoot.Residual >= 1);
        Assert.False(flat.HasConverged);
        Assert.Equal(0, flat.Steps);
    }

    [Fact]
    public void Solve_AtARootStaysThere()
    {
        var root = NewtonSystem.Solve(point => [point[0] - 2], [2.0]);

        Assert.True(root.HasConverged);
        Assert.Equal(0, root.Steps);
    }
}
