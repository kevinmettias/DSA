using DSAExperimentation.Algorithms.Search.DynamicProgramming;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.DynamicProgramming;

// The memoizer over a caller's property map (the review of cc92615f, item 3): identity-indexed storage with
// no graph. Every witness - hashed, dense, stamped - gives the default memo's answers; a memo kept across
// calls of one recurrence computes nothing it already holds; and a stamped memo cleared between queries
// recomputes from nothing, so one array serves many unrelated runs.
public sealed class PropertyMapMemoTests
{
    private const int Rows = 12;
    private const int Cols = 12;
    private static readonly ArrayVertices<int> States = new([.. Enumerable.Range(0, Rows * Cols)]);

    [Fact]
    public void EveryMapWitness_GivesTheDefaultMemosAnswers()
    {
        var start = State(Rows - 1, Cols - 1);
        var expected = Memoizer.Memoize(start, new LatticePaths());

        Assert.Equal(expected, Memoizer.Memoize(start, new LatticePaths(), new HashVertexMap<int, long>()));
        Assert.Equal(expected, Memoizer.Memoize(start, new LatticePaths(), new DenseVertexMap<int, long, ArrayVertices<int>>(States)));
        Assert.Equal(expected, Memoizer.Memoize(start, new LatticePaths(), new StampedDenseVertexMap<int, long, ArrayVertices<int>>(States)));
        Assert.Equal(705_432, expected);
    }

    [Fact]
    public void AMemoKeptAcrossCalls_ComputesNothingItAlreadyHolds()
    {
        var memo = new DenseVertexMap<int, long, ArrayVertices<int>>(States);
        var recurrence = new LatticePaths();

        Memoizer.Memoize(State(Rows - 1, Cols - 1), recurrence, memo);
        var first = recurrence.Computed;
        Memoizer.Memoize(State(Rows - 2, Cols - 3), recurrence, memo);

        Assert.Equal(Rows * Cols - 1, first);
        Assert.Equal(first, recurrence.Computed);
    }

    [Fact]
    public void AStampedMemoClearedBetweenQueries_RecomputesFromNothing()
    {
        var memo = new StampedDenseVertexMap<int, long, ArrayVertices<int>>(States);
        var recurrence = new LatticePaths();

        Memoizer.Memoize(State(5, 5), recurrence, memo);
        var once = recurrence.Computed;
        memo.Clear();
        Memoizer.Memoize(State(5, 5), recurrence, memo);

        Assert.Equal(2 * once, recurrence.Computed);
    }

    private static int State(int row, int col) => row * Cols + col;

    // Monotone lattice paths from (0, 0): one along the edges, otherwise the paths from above plus those
    // from the left; (0, 0) itself is never asked, every edge state answering 1 without recursing. Counts
    // how many states it computes.
    private sealed class LatticePaths : IRecurrence<int, long>
    {
        public int Computed { get; private set; }

        public long Replay(int state, IRecurrence<int, long> rest)
        {
            Computed++;
            var (row, col) = (state / Cols, state % Cols);

            return row == 0 || col == 0 ? 1 : rest.Replay(State(row - 1, col), rest) + rest.Replay(State(row, col - 1), rest);
        }
    }
}
