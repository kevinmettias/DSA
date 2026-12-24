using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.Reversi;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.Reversi;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Reversi;

// The estimate on positions counted by hand, and the ordering's use: 4x4 Reversi, a second-player win by
// eight, solved from fewer positions with the corners tried first than in the moves' own order.
public sealed partial class CornersAndMobilityTests
{
    private const int SecondPlayerMargin = -8;
    private const int ToTheEnd = 30;

    private static readonly ReversiBoard Small = new(4);

    [Fact]
    public void Evaluate_TheStart_IsEven() =>
        Assert.Equal(0, new CornersAndMobility(ReversiBoard.Othello).Evaluate(new ReversiGame(ReversiBoard.Othello).Start));

    [Fact]
    public void Evaluate_ACornerAndMoreMoves_CountForTheirHolder()
    {
        // 6x6: the mover holds the corner 0 and 2, the opponent 1 and 3. The mover can play 4, closing 3;
        // the opponent has nothing to close, the mover's corner standing past every line.
        var position = new BitboardPosition(Mask(0, 2), Mask(1, 3), IsLost: false);
        var estimate = new CornersAndMobility(new ReversiBoard(6));

        Assert.Equal(10 + 1, estimate.Evaluate(position));
        Assert.Equal(-11, estimate.Evaluate(new(position.Opponent, position.Mover, IsLost: false)));
    }

    [Fact]
    public void Evaluate_EveryCorner_StaysInsideTheMostAGameIsWonBy() =>
        Assert.Equal(15, new CornersAndMobility(Small).Evaluate(new(Mask(0, 3, 12, 15), 0, IsLost: false)));

    [Fact]
    public void Order_ACornerMove_ComesFirstAndTheRestByTheRepliesLeft()
    {
        // 6x6, the mover on 2 and 14 against 1 and 8: 0 closes 1 in the corner, 20's line is empty.
        var game = new ReversiGame(new ReversiBoard(6));
        var position = new BitboardPosition(Mask(2, 14), Mask(1, 8), IsLost: false);
        var moves = new int[game.MoveCount(position)];
        new CornersFirst(new ReversiBoard(6)).Order(position, moves);

        Assert.Equal(Enumerable.Range(0, moves.Length), moves.Order());
        Assert.Equal(Mask(0), game.Next(position, moves[0]).Opponent & Mask(0, 5, 30, 35));
    }

    [Fact]
    public void Value_Reversi4x4WithTheCornersFirst_IsTheSolvedMarginFromFewerPositions()
    {
        var game = new ReversiGame(Small);
        var (plain, ordered) = (new long[1], new long[1]);
        var plainValue = Solve<MoveNumberOrder<BitboardPosition>>(game, default, plain);
        var orderedValue = Solve<CornersFirst>(game, new(Small), ordered);

        Assert.Equal((SecondPlayerMargin, SecondPlayerMargin), (plainValue, orderedValue));
        Assert.True(ordered[0] < plain[0], $"{ordered[0]} against {plain[0]}");
    }

    private static int Solve<TOrdering>(ReversiGame game, TOrdering ordering, long[] moves)
        where TOrdering : struct, DSAExperimentation.Domain.Mathematics.Algebra.Game.IMoveOrdering<BitboardPosition> =>
        AlphaBeta.Value<CountingGame<ReversiGame, BitboardPosition, int>, CornersAndMobility, TOrdering, BitboardPosition, int>(
            new(game, moves), new(Small), ordering, game.Start, ToTheEnd);

    private static ulong Mask(params int[] cells) => cells.Aggregate(0UL, (mask, cell) => mask | (1UL << cell));
}
