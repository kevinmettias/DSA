using DSAExperimentation.Transitions.DecisionProcesses;

namespace DSAExperimentation.Tests.Transitions.DecisionProcesses;

// Bellman value iteration on finite discounted MDPs.
public sealed class MarkovDecisionProcessTests
{
    [Fact]
    public void ValueIteration_SolvesTheSelfLoopAndAbsorbingExamples()
    {
        var selfLoop = new MarkovDecisionProcess(
            1,
            1,
            0.9,
            [[[1.0]]],
            [[1.0]]);
        var values = BellmanValueIteration.Solve(selfLoop);

        Assert.Equal(10.0, values[0], 9);

        var chain = new MarkovDecisionProcess(
            2,
            1,
            0.5,
            [[[0.0, 1.0]], [[0.0, 1.0]]],
            [[1.0], [0.0]]);
        var chainValues = BellmanValueIteration.Solve(chain);

        Assert.Equal(1.0, chainValues[0], 9);
        Assert.Equal(0.0, chainValues[1], 9);
    }

    // A reward of 1 at every step is worth 1/(1 - discount), and the closer the discount is to 1 the longer it takes.
    [Theory]
    [InlineData(0.998)]
    [InlineData(0.9999)]
    public void ValueIteration_ReachesTheValueOfAPatientProcess(double discount)
    {
        var values = BellmanValueIteration.Solve(new MarkovDecisionProcess(1, 1, discount, [[[1.0]]], [[1.0]]));

        Assert.Equal(1.0, values[0] * (1 - discount), 9);
    }

    [Fact]
    public void IsWellFormed_RefusesWhatIsNotANumber()
    {
        Assert.False(new MarkovDecisionProcess(1, 1, double.NaN, [[[1.0]]], [[1.0]]).IsWellFormed());
        Assert.False(new MarkovDecisionProcess(1, 1, 0.5, [[[double.NaN]]], [[1.0]]).IsWellFormed());
        Assert.False(new MarkovDecisionProcess(1, 1, 0.5, [[[1.0]]], [[double.NaN]]).IsWellFormed());
    }
}
