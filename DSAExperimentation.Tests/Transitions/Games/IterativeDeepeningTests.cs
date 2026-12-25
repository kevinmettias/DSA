using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Properties;
using DSAExperimentation.Tests.Transitions.Games.Fixtures;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Tests.Transitions.Games;

// The deepening solver on games whose answers are known, and the parts it and the retrograde solvers are made of: a
// game under a move limit, a game's moves between position numbers, and predecessors that the caller supplies.
public sealed partial class IterativeDeepeningTests
{
    private const int MostPerTurn = 3;
    private const int LargestPile = 21;

    [Fact]
    public void Solve_EveryFixture_AgreesWithRetrogradeAnalysis()
    {
        TokenGraphGame[] games =
        [
            TokenGraphs.TakeAway(MostPerTurn, LargestPile), TokenGraphs.Loopy,
            TokenGraphs.Path(6, GameOutcome.Loss), TokenGraphs.Path(6, GameOutcome.Win), TokenGraphs.Path(6, GameOutcome.Draw),
        ];

        Assert.All(games, game =>
        {
            var expected = RetrogradeAnalysis.Solve<TokenGraphGame, int>(game);
            var actual = IterativeDeepening.Solve<TokenGraphGame, int>(game);

            Assert.All(Enumerable.Range(0, game.PositionCount), position => Assert.Equal(
                (expected.OutcomeOf(position), expected.MovesToEnd(position)),
                (actual.OutcomeOf(position), actual.MovesToEnd(position))));
        });
    }

    // Four stones lose, and one, two or three win, but only once the limit lets the line be played out.
    [Theory]
    [InlineData(4, 0, 0)]
    [InlineData(4, 1, 0)]
    [InlineData(4, 2, -1)]
    [InlineData(3, 0, 0)]
    [InlineData(3, 1, 1)]
    [InlineData(0, 0, -1)]
    public void ClockedGame_IsADrawUntilTheLimitAllowsTheLine(int pile, int movesLeft, int expected)
    {
        var clocked = new ClockedGame<TokenGraphGame, int>(TokenGraphs.TakeAway(MostPerTurn, LargestPile));

        Assert.Equal(expected, Negamax.Value<ClockedGame<TokenGraphGame, int>, (int, int), int>(clocked, (pile, movesLeft)));
    }

    [Fact]
    public void NumberedMoves_ListTheNumbersOfThePositionsMovedTo()
    {
        var moves = new NumberedMoves<TokenGraphGame, int>(new([[2, 1], [], [0]], GameOutcome.Loss)).Successors(0);

        Assert.Equal(2, moves.Count);
        Assert.Equal((2, 1), (moves.Get(0), moves.Get(1)));
    }

    [Fact]
    public void RetrogradeAnalysis_PredecessorsTheCallerSupplies_AreTheOnesWorkedBackAlong()
    {
        var game = TokenGraphs.TakeAway(MostPerTurn, LargestPile);
        var asked = new List<int>();

        var solved = RetrogradeAnalysis.Solve<TokenGraphGame, int, PilesAbove, ListChildren<int>>(game, new(LargestPile, asked));

        Assert.All(
            Enumerable.Range(0, game.PositionCount),
            pile => Assert.Equal(pile % (MostPerTurn + 1) == 0 ? GameOutcome.Loss : GameOutcome.Win, solved.OutcomeOf(pile)));
        Assert.Equal(Enumerable.Range(0, game.PositionCount), asked.Order());
    }

    [Fact]
    public void Value_AMemoKeptBetweenCalls_ValuesEachPositionOnce()
    {
        var clocked = new ClockedGame<TokenGraphGame, int>(TokenGraphs.Loopy);
        var memo = new HashVertexMap<(int Position, int MovesLeft), int>();

        var first = Negamax.Value<ClockedGame<TokenGraphGame, int>, (int, int), int, HashVertexMap<(int, int), int>>(clocked, (0, 5), memo);
        var held = memo.Values.Count;
        memo.Set((0, 5), first + 7);
        var again = Negamax.Value<ClockedGame<TokenGraphGame, int>, (int, int), int, HashVertexMap<(int, int), int>>(clocked, (0, 5), memo);

        Assert.True(held > 1);
        Assert.Equal(first + 7, again);
    }

    // The piles a take-away move could have come from, worked out rather than found by reversing the moves.
    private readonly struct PilesAbove(int largest, List<int> asked) : IPredecessors<int, ListChildren<int>>
    {
        public ListChildren<int> Predecessors(int vertex)
        {
            asked.Add(vertex);

            return new([.. Enumerable.Range(vertex + 1, MostPerTurn).Where(IsPile)]);
        }

        private bool IsPile(int size) => size <= largest;
    }
}
