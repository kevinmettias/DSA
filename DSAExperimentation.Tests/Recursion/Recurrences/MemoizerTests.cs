using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Tests.Recursion.Recurrences.Fixtures;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

public sealed partial class MemoizerTests
{
    private const int GridRows = 3;
    private const int GridCols = 3;

    [Fact]
    public void Memoize_Fibonacci_ReturnsCorrectValue()
    {
        var result = Memoizer.Memoize<int, long>(10, new WaysFromPreviousTwoSteps());

        Assert.Equal(55, result);
    }

    [Fact]
    public void Memoize_Fibonacci_CallsRecurrenceOncePerDistinctState()
    {
        var recurrence = new CountedRecurrence<int, long>(new WaysFromPreviousTwoSteps());

        // Naive unmemoized fib(30) makes ~2.7M calls; memoized makes exactly one
        // per distinct state 0..30.
        Memoizer.Memoize<int, long>(30, recurrence);

        Assert.Equal(31, recurrence.Calls);
    }

    [Fact]
    public void Memoize_TupleState_CountsUniquePathsInGrid()
    {
        var result = Memoizer.Memoize<(int, int), long>((0, 0), new DownAndRightPaths(GridRows, GridCols));

        Assert.Equal(6, result);
    }

    [Fact]
    public void Memoize_TupleState_CallsRecurrenceOncePerDistinctCell()
    {
        var recurrence = new CountedRecurrence<(int, int), long>(new DownAndRightPaths(GridRows, GridCols));

        Memoizer.Memoize<(int, int), long>((0, 0), recurrence);

        // (0,0),(1,0),(0,1),(2,0),(1,1),(0,2),(2,1),(1,2) - every cell a down/right
        // walk actually queries before hitting an edge. (2,2) itself is never
        // queried: every path already returned at the edge one step before it.
        Assert.Equal(8, recurrence.Calls);
    }

    [Fact]
    public void Memoize_WithCustomComparer_TreatsComparerEqualStatesAsSameSubproblem()
    {
        var recurrence = new CountedRecurrence<string, int>(
            new TwoSpellingsOfOneState("start", "a", "A"));

        var result = Memoizer.Memoize<string, int>("start", recurrence, StringComparer.OrdinalIgnoreCase);

        Assert.Equal(2, result);
        Assert.Equal(2, recurrence.Calls);
    }

    // What a comparer leaves out must not matter to the result. 0 leads to 3 directly and by way of 1 and 2, so the lengths
    // are 1 and 3. When states are told apart by their vertex alone, 3 has the length of whichever way came first, and the
    // sum is wrong in a different way for each order of the children.
    [Fact]
    public void Memoize_WithAComparerThatLeavesOutTooMuch_DependsOnTheOrder()
    {
        var byVertex = EqualityComparer<(int Vertex, int Length)>.Create(
            (left, right) => left.Vertex == right.Vertex, state => state.Vertex);
        var longWayFirst = new LengthsOfAllWaysDown([[1, 3], [2], [3], []]);
        var shortWayFirst = new LengthsOfAllWaysDown([[3, 1], [2], [3], []]);

        Assert.Equal(4, Memoizer.Memoize<(int Vertex, int Length), int>((0, 0), longWayFirst));
        Assert.Equal(4, Memoizer.Memoize<(int Vertex, int Length), int>((0, 0), shortWayFirst));
        Assert.Equal(6, Memoizer.Memoize<(int Vertex, int Length), int>((0, 0), longWayFirst, byVertex));
        Assert.Equal(2, Memoizer.Memoize<(int Vertex, int Length), int>((0, 0), shortWayFirst, byVertex));
    }

    [Fact]
    public void Memoize_StartStateIsBaseCase_ReturnsWithoutRecursing()
    {
        var recurrence = new CountedRecurrence<int, int>(new TheStateIsItsOwnAnswer());

        var result = Memoizer.Memoize<int, int>(0, recurrence);

        Assert.Equal(0, result);
        Assert.Equal(1, recurrence.Calls);
    }

    // The cache MemoRun.Replay consults belongs to the run, never to the recurrence or to
    // Memoizer: a second Memoize over the same recurrence is a second run, so it must ask for
    // every state again rather than answer from a cache the first run left behind. WaysTo(5)
    // reaches the six distinct states 0..5, which is why the second run doubles the tally.
    [Fact]
    public void Replay_ASecondMemoizeOverTheSameRecurrence_StartsFromAnEmptyCache()
    {
        var recurrence = new CountedRecurrence<int, long>(new WaysFromPreviousTwoSteps());

        Memoizer.Memoize<int, long>(5, recurrence);

        var callsAfterFirstRun = recurrence.Calls;
        var secondResult = Memoizer.Memoize<int, long>(5, recurrence);

        Assert.Equal(6, callsAfterFirstRun);
        Assert.Equal(5, secondResult);
        Assert.Equal(12, recurrence.Calls);
    }
}
