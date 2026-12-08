using DSAExperimentation.Algorithms.Search.Backtracking;

namespace DSAExperimentation.Tests.Algorithms.Search.Backtracking;

// The statically composed backtracking engine (program S, R5): a rules struct written for N-Queens, with no
// delegate in the loop, finds exactly the solutions the delegate steps find on the same boards, and stops at
// the first solution when its OnSolution says so.
public sealed partial class BacktrackTests
{
    private const int SmallestBoard = 4;
    private const int LargestBoard = 7;

    [Fact]
    public void TrySearch_UnderARulesStruct_CountsWhatTheDelegateStepsCount()
    {
        for (var size = SmallestBoard; size <= LargestBoard; size++)
        {
            var byRules = new QueensBoard(size);
            var bySteps = new QueensBoard(size);

            Backtrack.TrySearch<QueensBoard, int, QueensRules>(byRules, new QueensRules(StopAtFirst: false));
            Backtrack.TrySearch(bySteps, QueensSteps());

            Assert.Equal(bySteps.Solutions, byRules.Solutions);
        }
    }

    [Fact]
    public void TrySearch_UnderARulesStruct_StopsAtTheFirstSolutionWhenAsked()
    {
        var board = new QueensBoard(LargestBoard);

        var stopped = Backtrack.TrySearch<QueensBoard, int, QueensRules>(board, new QueensRules(StopAtFirst: true));

        Assert.True(stopped);
        Assert.Equal(1, board.Solutions);
    }

    [Fact]
    public void TrySearch_UnderARulesStruct_RestoresTheBoardAfterStopping()
    {
        var board = new QueensBoard(LargestBoard);

        Backtrack.TrySearch<QueensBoard, int, QueensRules>(board, new QueensRules(StopAtFirst: true));

        Assert.Equal(0, board.Row);
    }

    private static BacktrackingSteps<QueensBoard, int> QueensSteps() =>
        new(
            IsSolution: board => board.Row == board.Size,
            Candidates: board => Enumerable.Range(0, board.Size).Where(board.IsSafe),
            Choose: (board, column) => board.Place(column),
            Unchoose: (board, _) => board.Row--,
            OnSolution: board =>
            {
                board.Solutions++;
                return false;
            });

    // A board filled row by row: the column of each placed queen, how many rows are placed, and how many
    // solutions the search has reported.
    private sealed class QueensBoard(int size)
    {
        private readonly int[] _columns = new int[size];

        public int Size { get; } = size;

        public int Row { get; set; }

        public int Solutions { get; set; }

        public bool IsSafe(int column) =>
            Enumerable.Range(0, Row).All(row => _columns[row] != column && Math.Abs(_columns[row] - column) != Row - row);

        public void Place(int column)
        {
            _columns[Row] = column;
            Row++;
        }
    }

    // N-Queens as a rules struct: the same five steps, compiled into the engine instead of called through
    // delegates.
    private readonly record struct QueensRules(bool StopAtFirst) : IBacktrackingRules<QueensBoard, int>
    {
        public bool IsSolution(QueensBoard state) => state.Row == state.Size;

        public IEnumerable<int> Candidates(QueensBoard state) => Enumerable.Range(0, state.Size).Where(state.IsSafe);

        public void Choose(QueensBoard state, int choice) => state.Place(choice);

        public void Unchoose(QueensBoard state, int choice) => state.Row--;

        public bool ShouldStopAt(QueensBoard state)
        {
            state.Solutions++;
            return StopAtFirst;
        }
    }
}
