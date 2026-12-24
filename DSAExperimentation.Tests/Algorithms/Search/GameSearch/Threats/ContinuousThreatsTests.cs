using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Algorithms.Search.GameSearch.Threats;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.PositionalGames.Fixtures;
using Gomoku = DSAExperimentation.Domain.Games.PositionalGames.InARow.InARowGame<
    DSAExperimentation.Domain.Games.PositionalGames.InARow.GomokuBoard,
    DSAExperimentation.Domain.Games.PositionalGames.InARow.KOrMore>;
using TicTacToe = DSAExperimentation.Domain.Games.PositionalGames.InARow.InARowGame<
    DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe.TicTacToeBoard,
    DSAExperimentation.Domain.Games.PositionalGames.InARow.KOrMore>;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Threats;

// Every win it finds is a win: on all of tic-tac-toe, against negamax. Over winning at once it is
// victory by continuous fours, so on Gomoku it must find a win exactly where ContinuousFours does; over
// that it finds wins with no four to start from, such as two open threes made by one stone.
public sealed partial class ContinuousThreatsTests
{
    // One X at (7,7) makes an open three along row 7 and another down column 7.
    private static readonly string[] DoubleThree =
    [
        "O.............O",
        "...............",
        "...............",
        "...............",
        "...............",
        "...............",
        "...............",
        "........XX.....",
        ".......X.......",
        ".......X.......",
        "...............",
        "...............",
        "...............",
        "...............",
        "O.............O",
    ];

    public static TheoryData<string[], int, bool> Fours => new()
    {
        { GomokuPositions.BrokenFour, 0, true },
        { GomokuPositions.DoubleFour, 0, false },
        { GomokuPositions.DoubleFour, 1, true },
        { GomokuPositions.CounterFourBlockedByAFour, 1, false },
        { GomokuPositions.CounterFourBlockedByAFour, 2, true },
        { GomokuPositions.CounterFour, 3, false },
        { DoubleThree, 3, false },
    };

    [Theory]
    [MemberData(nameof(Fours))]
    public void TryFind_OverWinningAtOnce_IsVictoryByContinuousFours(string[] rows, int mostThreats, bool wins)
    {
        var game = Game();
        var threats = new ContinuousThreats<Gomoku, Gomoku, WinAtOnce<Gomoku, Bitboard256Position, int>, Bitboard256Position, int>(
            game, game, new(game), mostThreats);

        Assert.Equal(wins, threats.TryFind(GomokuDiagram.Position(rows), out var move));
        Assert.Equal(wins, move >= 0);
    }

    [Fact]
    public void TryFind_OverContinuousFours_FindsAWinWithNoFourToStartFrom()
    {
        var game = Game();
        var position = GomokuDiagram.Position(DoubleThree);
        var threats = new ContinuousThreats<Gomoku, Gomoku, WinByFours<GomokuBoard, KOrMore>, Bitboard256Position, int>(game, game, new(game), 1);

        Assert.False(ContinuousFours.TryFindWin(game, position, out _));
        Assert.True(threats.TryFind(position, out var move));

        // The stone the search plays must leave X two threes or more: the crossing is one such cell.
        var after = game.Next(position, move);
        Assert.True(EveryReplyLosesToFours(game, after));
    }

    [Fact]
    public void TryFind_EveryTicTacToePosition_IsNeverWrongAndFindsEveryForkInTime()
    {
        var game = new TicTacToe(MnkGame<TicTacToeBoard>.Board);
        var threats = new ContinuousThreats<TicTacToe, TicTacToe, WinAtOnce<TicTacToe, Bitboard256Position, int>, Bitboard256Position, int>(
            game, game, new(game), 4);
        var (found, won) = (0, 0);

        foreach (var state in Reachable(game).Where(state => game.MoveCount(state) > 0))
        {
            var isWon = Negamax.Value<TicTacToe, Bitboard256Position, int>(game, state) > 0;
            won += isWon ? 1 : 0;

            if (threats.TryFind(state, out var move))
            {
                found++;
                Assert.True(isWon);
                Assert.True(Negamax.Value<TicTacToe, Bitboard256Position, int>(game, game.Next(state, move)) < 0);
            }
        }

        // Tic-tac-toe has wins that start with a quiet move, so not every win is one of threats.
        Assert.InRange(found, won / 2, won);
    }

    private static Gomoku Game() => new(MnkGame<GomokuBoard>.Board);

    private static bool EveryReplyLosesToFours(Gomoku game, Bitboard256Position after) =>
        Enumerable.Range(0, game.MoveCount(after)).All(reply => ContinuousFours.TryFindWin(game, game.Next(after, reply), out _));

    private static HashSet<Bitboard256Position> Reachable(TicTacToe game)
    {
        var seen = new HashSet<Bitboard256Position> { default };
        var open = new Queue<Bitboard256Position>(seen);

        while (open.TryDequeue(out var state))
        {
            for (var move = 0; move < game.MoveCount(state); move++)
            {
                if (seen.Add(game.Next(state, move)))
                {
                    open.Enqueue(game.Next(state, move));
                }
            }
        }

        return seen;
    }
}
