using DSAExperimentation.Domain.Devices.Locks;
using DSAExperimentation.Domain.Mathematics.Numerals;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.States;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Domain.Devices.Locks;

public sealed partial class LockTurnsTests
{
    [Fact]
    public void StateCount_IsEveryCombination() => Assert.Equal(10_000, new LockTurns<FourDigitLock, DecimalDigits>().StateCount);

    [Fact]
    public void MaxSuccessors_IsTwoTurnsPerWheel() => Assert.Equal(8, new LockTurns<FourDigitLock, DecimalDigits>().MaxSuccessors);

    [Fact]
    public void StateAt_IsTheNumberedCombination() => Assert.Equal("0042", new LockTurns<FourDigitLock, DecimalDigits>().StateAt(42));

    [Fact]
    public void WriteSuccessors_AreTheCombinationsOneTurnAway()
    {
        var successors = new string[8];

        var written = new LockTurns<FourDigitLock, DecimalDigits>().WriteSuccessors("0009", successors);

        Assert.Equal(8, written);
        Assert.Equal(["1009", "9009", "0109", "0909", "0019", "0099", "0000", "0008"], successors);
    }

    // Every turn can be undone, so the graph of the whole lock joins each combination to all eight
    // others one turn away, and each of them back.
    [Fact]
    public void StateGraph_OfTheWholeLock_JoinsEveryCombinationToEightOthersBothWays()
    {
        var graph = StateGraph<string>.Build(new LockTurns<FourDigitLock, DecimalDigits>(), new EveryState<string>());

        Assert.Equal(10_000, graph.Count);
        Assert.True(graph.TryGetNode("0000", out var start));
        Assert.Equal(8, start.Successors.Count);
        Assert.All(start.Successors, successor => Assert.Contains(start, successor.Successors));
    }

    // The value-vertex arm answers the same fewest-turns question as the state graph: the lock's
    // 10,000 combinations are the universe's vertices, its successor witness turns each wheel, and
    // the early-stopping search reaches "5555" in the twenty clicks the node walk counts.
    [Fact]
    public void StateSpaceArm_AnswersTheTurnsTheStateGraphAnswers()
    {
        var space = new LockTurns<FourDigitLock, DecimalDigits>();
        var filter = new EveryState<string>();
        var graph = StateGraph<string>.Build(space, filter);
        Assert.True(graph.TryGetNode("0000", out var start));
        Assert.True(graph.TryGetNode("5555", out var target));

        var viaNodes = BreadthFirstDistances.To<StateNode<string>, StateTopology<string>, ListChildren<StateNode<string>>>(start, target);
        var viaUniverse = BreadthFirstDistances.To<
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
            string,
            StateChildren<string>>(
            new StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>(space, filter),
            new StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>(space, filter),
            "0000",
            "5555");

        Assert.Equal(20, viaUniverse);
        Assert.Equal(viaNodes, viaUniverse);
    }
}
