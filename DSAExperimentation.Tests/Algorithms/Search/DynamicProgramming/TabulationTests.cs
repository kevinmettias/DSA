using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming;

// Tabulation's contract: every state filled once in ascending order with the same recurrences the
// memoizers run, the stack constant however deep the chain, and a forward read reported rather than
// answered with a default.
public sealed partial class TabulationTests
{
    private const int FibonacciArgument = 30;

    [Fact]
    public void Fill_TheFibonacciRecurrence_ReturnsEveryStatesResult()
    {
        var results = Tabulation.Fill(11, new WaysFromPreviousTwoSteps());

        Assert.Equal(11, results.Length);
        Assert.Equal(55, results[10]);
        Assert.Equal([0, 1, 1, 2, 3, 5, 8, 13, 21, 34, 55], results);
    }

    // The same claim DenseMemoizerTests makes: one recurrence call per state, in order.
    [Fact]
    public void Fill_EveryState_CallsTheRecurrenceOnce()
    {
        var recurrence = new CountedRecurrence<int, long>(new WaysFromPreviousTwoSteps());

        Tabulation.Fill(FibonacciArgument + 1, recurrence);

        Assert.Equal(FibonacciArgument + 1, recurrence.Calls);
    }

    // A dependency chain deeper than any call stack: the memoizers would recurse to its depth.
    [Fact]
    public void Fill_ALongChain_DoesNotRecurse()
    {
        var results = Tabulation.Fill(200_000, new PreviousPlusOne());

        Assert.Equal(199_999, results[^1]);
    }

    // The family's equivalence claim, checked as one law rather than four separate hand cases: the
    // dictionary memo, the dense memo, the whole-table tabulation and the two-slot rolling one all
    // evaluate the same recurrence to the same answer at every state.
    [Fact]
    public void EveryEvaluationStrategy_AgreesOnTheSameRecurrence()
    {
        for (var state = 0; state <= 40; state++)
        {
            var memoized = Memoizer.Memoize(state, new WaysFromPreviousTwoSteps());
            var dense = DenseMemoizer.Memoize(state, state + 1, new WaysFromPreviousTwoSteps());
            var tabulated = Tabulation.Fill(state + 1, new WaysFromPreviousTwoSteps())[^1];
            var windowed = RollingTabulation.Fill(state + 1, window: 2, new WaysFromPreviousTwoSteps());

            Assert.Equal(memoized, dense);
            Assert.Equal(memoized, tabulated);
            Assert.Equal(memoized, windowed);
        }
    }

    [Fact]
    public void Fill_AStateReadingALaterState_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Tabulation.Fill(3, new ReadsTheNextState()));

    [Fact]
    public void Fill_AStateReadingANegativeState_Throws() =>
        Assert.Throws<InvalidOperationException>(() => Tabulation.Fill(2, new ReadsBeforeTheFirst()));

    [Fact]
    public void Fill_NoStates_ReturnsAnEmptyTable() => Assert.Empty(Tabulation.Fill(0, new PreviousPlusOne()));

    [Fact]
    public void Fill_ANegativeCount_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Tabulation.Fill(-1, new PreviousPlusOne()));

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

    private sealed class ReadsTheNextState : IRecurrence<int, int>
    {
        public int Replay(int state, IRecurrence<int, int> rest) => rest.Replay(state + 1, rest);
    }

    private sealed class ReadsBeforeTheFirst : IRecurrence<int, int>
    {
        public int Replay(int state, IRecurrence<int, int> rest) => rest.Replay(-1, rest);
    }
}
