using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StateSpaceModelTests
{
    [Fact]
    public void StateSpaceModel_StepsAndChecksControllabilityAndObservability()
    {
        var model = new StateSpaceModel(
            [[0, 1], [-2, -3]],
            [[0], [1]],
            [[1, 0]],
            [[0]]);

        var (nextState, output) = model.Step([1, 2], [0]);
        Assert.Equal([2, -8], nextState);
        Assert.Equal([1], output);
        Assert.True(model.IsControllable());
        Assert.True(model.IsObservable());

        var hidden = new StateSpaceModel(
            [[1, 0], [0, 2]],
            [[1], [0]],
            [[1, 0]],
            [[0]]);
        Assert.False(hidden.IsControllable());
        Assert.False(hidden.IsObservable());
    }

    // A diagonal system with distinct modes, each driven and measured, is controllable and observable
    // however slow or fast the modes are.
    [Theory]
    [InlineData(1e-6)]
    [InlineData(1e-3)]
    [InlineData(1.0)]
    [InlineData(1e6)]
    public void DistinctDrivenModes_AreControllableAtEveryTimeScale(double scale)
    {
        const int Modes = 20;
        var a = Enumerable.Range(0, Modes)
            .Select(row => Enumerable.Range(0, Modes).Select(column => row == column ? scale * (row + 1) : 0).ToArray())
            .ToArray();
        double[][] b = [.. Enumerable.Repeat(0, Modes).Select(_ => new[] { 1e-9 })];
        double[][] c = [[.. Enumerable.Repeat(1e9, Modes)]];
        var model = new StateSpaceModel(a, b, c, [[0]]);

        Assert.True(model.IsControllable());
        Assert.True(model.IsObservable());
    }

    // (1,1) is an eigenvector with eigenvalue 0.3, and in the second system (1,1,1) is in the kernel, so
    // the input reaches one direction only. Rounding makes both relations slightly inexact.
    [Theory]
    [InlineData(1.0)]
    [InlineData(1e6)]
    [InlineData(1e-6)]
    public void InputAlongAnEigenvector_IsNotControllableAtAnyScale(double scale)
    {
        double[][] eigen = [[0.1 * scale, 0.2 * scale], [0.3 * scale, 0]];
        double[][] kernel =
        [
            [0.1 * scale, 0.2 * scale, -0.3 * scale],
            [0.3 * scale, -0.1 * scale, -0.2 * scale],
            [-0.2 * scale, 0.5 * scale, -0.3 * scale],
        ];

        Assert.False(new StateSpaceModel(eigen, [[1], [1]], [[1, 0]], [[0]]).IsControllable());
        Assert.False(new StateSpaceModel(kernel, [[1], [1], [1]], [[1, 0, 0]], [[0]]).IsControllable());
    }
}
