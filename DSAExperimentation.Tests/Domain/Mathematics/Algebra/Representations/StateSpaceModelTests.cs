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
}
