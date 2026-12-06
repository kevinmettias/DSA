using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming;

// Rolling tabulation's contract: the same recurrences the other engines run, evaluated in ascending
// order with only the last window kept, answering the last state; a read that reaches outside the
// window or forward is reported, and the window must be stated honestly for the recurrence in use.
public sealed partial class RollingTabulationTests
{
    [Fact]
    public void Fill_TheFibonacciRecurrence_AnswersTheLastState()
    {
        var result = RollingTabulation.Fill(11, window: 2, new WaysFromPreviousTwoSteps());

        Assert.Equal(55, result);
    }

    [Fact]
    public void Fill_ALargeRangeWithASmallWindow_StillAnswersTheLastState()
    {
        var result = RollingTabulation.Fill(100_000, window: 2, new PreviousPlusOne());

        Assert.Equal(99_999, result);
    }

    [Fact]
    public void Fill_AReadReachingOutsideTheWindow_Throws() =>
        Assert.Throws<InvalidOperationException>(
            () => RollingTabulation.Fill(3, window: 1, new WaysFromPreviousTwoSteps()));

    [Fact]
    public void Fill_AReadOfTheCurrentState_Throws() =>
        Assert.Throws<InvalidOperationException>(
            () => RollingTabulation.Fill(2, window: 2, new ReadsItself()));

    [Fact]
    public void Fill_ANegativeRead_Throws() =>
        Assert.Throws<InvalidOperationException>(
            () => RollingTabulation.Fill(2, window: 2, new ReadsBeforeTheFirst()));

    // The windowed engine against the whole-table one on the same recurrence: only the storage differs.
    [Fact]
    public void Fill_AgreesWithTabulation_OnTheSameRecurrence()
    {
        for (var stateCount = 1; stateCount <= 30; stateCount++)
        {
            var whole = Tabulation.Fill(stateCount, new WaysFromPreviousTwoSteps());
            var windowed = RollingTabulation.Fill(stateCount, window: 2, new WaysFromPreviousTwoSteps());

            Assert.Equal(whole[^1], windowed);
        }
    }

    [Fact]
    public void Fill_AWindowBelowOne_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RollingTabulation.Fill(2, window: 0, new PreviousPlusOne()));

    [Fact]
    public void Fill_NoStates_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RollingTabulation.Fill(0, window: 2, new PreviousPlusOne()));

    private sealed class PreviousPlusOne : IRecurrence<int, int>
    {
        public int Replay(int state, IRecurrence<int, int> rest)
        {
            if (state == 0)
            {
                return 0;
            }

            return rest.Replay(state - 1, rest) + 1;
        }
    }

    private sealed class ReadsItself : IRecurrence<int, int>
    {
        public int Replay(int state, IRecurrence<int, int> rest) => rest.Replay(state, rest);
    }

    private sealed class ReadsBeforeTheFirst : IRecurrence<int, int>
    {
        public int Replay(int state, IRecurrence<int, int> rest) => rest.Replay(-1, rest);
    }
}
