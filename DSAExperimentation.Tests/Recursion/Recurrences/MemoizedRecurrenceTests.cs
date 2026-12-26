using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Tests.Recursion.Recurrences.Fixtures;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

public sealed class MemoizedRecurrenceTests
{
    // A second request for a state is answered with the very result that was stored, and the recurrence is not asked again.
    [Fact]
    public void Replay_AStateAskedForTwice_IsWorkedOutOnce()
    {
        var recurrence = new TwoBranchesOntoOneState();

        var result = Memoizer.Memoize<int, int[]>(1, recurrence);

        Assert.Same(recurrence.FirstObservation, recurrence.SecondObservation);
        Assert.Same(recurrence.FirstObservation, result);
        Assert.Equal(1, recurrence.Computations);
    }

    // One recursion can be asked for one state after another, and keeps what it found.
    [Fact]
    public void Replay_AskedAgain_KeepsItsResults()
    {
        var recurrence = new TwoBranchesOntoOneState();
        var run = new MemoizedRecurrence<int, int[], HashVertexMap<int, int[]>>(new(), recurrence);

        Assert.Same(run.Replay(1, run), run.Replay(1, run));
        Assert.Equal(1, recurrence.Computations);
    }
}
