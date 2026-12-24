using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.PositionalGames.Fixtures;
using Gomoku = DSAExperimentation.Domain.Games.PositionalGames.InARow.InARowGame<
    DSAExperimentation.Domain.Games.PositionalGames.InARow.GomokuBoard,
    DSAExperimentation.Domain.Games.PositionalGames.InARow.KOrMore>;
using Near = DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames.CellsNearStones<
    DSAExperimentation.Domain.Games.PositionalGames.InARow.GomokuBoard,
    DSAExperimentation.Domain.Games.PositionalGames.InARow.KOrMore>;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// Cut to its candidates a game is worth what best play among them is worth: the whole game's value when a
// best move is always kept, less when it is not. On Gomoku the candidates near the stones find the same
// move as the whole board from a fraction of the positions.
public sealed partial class CandidateGameTests
{
    private const int Depth = 3;
    private const int Reach = 2;

    [Fact]
    public void Value_WhenEveryPileKeepsItsBestMove_IsTheWholeGames()
    {
        // Leaving a multiple of four is always possible with the moves kept, all but taking one from a
        // pile that is two or three more than one.
        var whole = new TakeAwayGame(3);
        var cut = new CandidateGame<TakeAwayGame, DropTakingOne, int, int>(whole, default);

        for (var pile = 0; pile <= 20; pile++)
        {
            Assert.Equal(Negamax.Value<TakeAwayGame, int, int>(whole, pile), CutValue(cut, pile));
        }
    }

    [Fact]
    public void Value_WhenTheBestMoveIsDropped_IsWhatTheRestAreWorth()
    {
        // Only the smallest take is left, so the players alternate and an even pile is lost.
        var cut = new CandidateGame<TakeAwayGame, OnlyTheFirst, int, int>(new(3), default);

        Assert.Equal([-1, 1, -1, 1, -1, 1, -1], Enumerable.Range(0, 7).Select(pile => CutValueOf(cut, pile)));
    }

    [Fact]
    public void BestMove_GomokuNearTheStones_IsTheWholeBoardsFromFewerPositions()
    {
        var game = new Gomoku(MnkGame<GomokuBoard>.Board);
        var near = new Near(game, Reach);
        var position = GomokuDiagram.Position(GomokuPositions.DoubleFour);
        var ordering = new ThreatsFirstCells<GomokuBoard, KOrMore>(game);
        var wholeMoves = new long[1];
        var nearMoves = new long[1];
        var whole = AlphaBeta.BestMove<
            CountingGame<Gomoku, Bitboard256Position, int>, ShiftedOpenLinesEvaluation<GomokuBoard, KOrMore>,
            ThreatsFirstCells<GomokuBoard, KOrMore>, Bitboard256Position, int>(
            new(game, wholeMoves), new(game), ordering, position, Depth);
        var candidates = new CandidateGame<CountingGame<Gomoku, Bitboard256Position, int>, Near, Bitboard256Position, int>(new(game, nearMoves), near);
        var cut = AlphaBeta.BestMove<
            CandidateGame<CountingGame<Gomoku, Bitboard256Position, int>, Near, Bitboard256Position, int>,
            ShiftedOpenLinesEvaluation<GomokuBoard, KOrMore>,
            CandidateOrdering<Gomoku, ThreatsFirstCells<GomokuBoard, KOrMore>, Near, Bitboard256Position>, Bitboard256Position, int>(
            candidates, new(game), new(game, ordering, near), position, Depth);

        Assert.Equal((whole.Move, whole.Value), (candidates.MoveInGame(position, cut.Move), cut.Value));
        Assert.True(nearMoves[0] < wholeMoves[0], $"{nearMoves[0]} against {wholeMoves[0]}");
    }

    [Fact]
    public void Order_AnOrderingOfTheWholeGame_KeepsItsOrderAmongTheCandidates()
    {
        var game = new TakeAwayGame(3);
        var ordering = new CandidateOrdering<TakeAwayGame, ReversedMoveOrder<int>, DropTakingOne, int>(game, default, default);
        var moves = new int[2];

        ordering.Order(10, moves);

        // The whole game's order is 2, 1, 0; without 0, moves 1 and 2 are candidates 0 and 1.
        Assert.Equal([1, 0], moves);
    }

    private static int CutValue(CandidateGame<TakeAwayGame, DropTakingOne, int, int> game, int pile) =>
        Negamax.Value<CandidateGame<TakeAwayGame, DropTakingOne, int, int>, int, int>(game, pile);

    private static int CutValueOf(CandidateGame<TakeAwayGame, OnlyTheFirst, int, int> game, int pile) =>
        Negamax.Value<CandidateGame<TakeAwayGame, OnlyTheFirst, int, int>, int, int>(game, pile);

    // Drops taking one stone from piles where taking two or three is right, two or three past a multiple
    // of four, and keeps every other pile's moves.
    private readonly struct DropTakingOne : ICandidateMoves<int>
    {
        public int Count(int state) => Math.Min(state, 3) - Dropped(state);

        public int MoveOf(int state, int candidate) => candidate + Dropped(state);

        private static int Dropped(int state) => state % 4 >= 2 ? 1 : 0;
    }

    private readonly struct OnlyTheFirst : ICandidateMoves<int>
    {
        public int Count(int state) => 1;

        public int MoveOf(int state, int candidate) => candidate;
    }
}
