using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;
using DSAExperimentation.Tests.Domain.Games.PositionalGames.InARow.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// Searches run with the symmetric transposition table (program S, R7): solved to the end with alpha-beta, each finds the
// value a plain table and no table find - tic-tac-toe a draw, three in a row on 4 by 4 and gravity's 4 by 4 from the
// empty board, a mirrored 5 by 4 opening - while storing fewer positions, every one canonical. From openings with no
// symmetry no two reached positions are images of each other, so the table stores what a plain one does and still finds
// the same value.
public sealed partial class SymmetricTableSearchTests
{
    private const int Seed = 2026;
    private const int Openings = 3;
    private const int OpeningStones = 10;

    [Fact]
    public void Value_OnTicTacToe_IsADrawStoringFewerPositions()
    {
        var solved = SolvedAlike<FreePlacement, TicTacToeBoard, BoardSymmetries<TicTacToeBoard>>(default);

        Assert.Equal(0, solved.Value);
        Assert.True(solved.Symmetric < solved.Plain, $"symmetric {solved.Symmetric} positions, plain {solved.Plain}");
    }

    [Fact]
    public void Value_OnFourByFourThreeInARow_MatchesThePlainTableStoringFewerPositions()
    {
        var solved = SolvedAlike<FreePlacement, FourByFourBoard, BoardSymmetries<FourByFourBoard>>(default);

        Assert.True(solved.Symmetric < solved.Plain, $"symmetric {solved.Symmetric} positions, plain {solved.Plain}");
    }

    [Fact]
    public void Value_OnFourByFourUnderGravity_MatchesThePlainTableStoringFewerPositions()
    {
        var solved = SolvedAlike<Gravity<FourByFourBoard>, FourByFourBoard, GravityMirror<FourByFourBoard>>(default);

        Assert.True(solved.Symmetric < solved.Plain, $"symmetric {solved.Symmetric} positions, plain {solved.Plain}");
    }

    // Ten stones placed in mirror pairs across the board's vertical middle line, and two on that line, so the opening is
    // its own mirror image and its subtree holds positions in mirrored pairs; no row, column or diagonal holds four.
    [Fact]
    public void Value_FromAMirroredFiveByFourOpening_MatchesThePlainTableStoringFewerPositions()
    {
        var opening = Game<FreePlacement, FiveByFourBoard>().Replay([0, 1, 4, 3, 16, 15, 18, 19, 7, 12]);
        var solved = SolvedAlike<FreePlacement, FiveByFourBoard, BoardSymmetries<FiveByFourBoard>>(opening);

        Assert.True(solved.Symmetric < solved.Plain, $"symmetric {solved.Symmetric} positions, plain {solved.Plain}");
    }

    [Fact]
    public void Value_FromRandomFiveByFourOpenings_MatchesThePlainTable()
    {
        var game = Game<FreePlacement, FiveByFourBoard>();
        var random = new Random(Seed);

        for (var opening = 0; opening < Openings; opening++)
        {
            var solved = SolvedAlike<FreePlacement, FiveByFourBoard, BoardSymmetries<FiveByFourBoard>>(RandomOpening(game, random, OpeningStones));

            Assert.True(solved.Symmetric <= solved.Plain, $"symmetric {solved.Symmetric} positions, plain {solved.Plain}");
        }
    }

    // Solves a position to the end with alpha-beta under no table, a plain counting table and the symmetric table over
    // another, holds the three values equal and every position the symmetric table stored canonical, and gives the value
    // with the two tables' position counts.
    private static (int Value, int Plain, int Symmetric) SolvedAlike<TPlacement, TShape, TSymmetry>(BitboardPosition start)
        where TPlacement : struct, IBitboardPlacement
        where TShape : struct, IMnkShape
        where TSymmetry : struct, IPositionSymmetry<BitboardPosition>
    {
        var game = Game<TPlacement, TShape>();
        var depth = MnkGame<TShape>.CellCount;
        var plain = new CountingTable();
        var beneath = new CountingTable();

        var untabled = Solve<TPlacement, NoTranspositions<BitboardPosition, int>>(game, default, start, depth);
        var tabled = Solve<TPlacement, CountingTable>(game, plain, start, depth);
        var symmetric = Solve<TPlacement, SymmetricTranspositionTable<BitboardPosition, int, CountingTable, TSymmetry>>(game, new(beneath), start, depth);

        Assert.Equal((untabled, untabled), (tabled, symmetric));
        Assert.All(beneath.Positions, position => Assert.Equal(position, TSymmetry.Canonicalize(position).Canonical));
        return (untabled, plain.Count, beneath.Count);
    }

    private static int Solve<TPlacement, TTable>(BitboardGame<TPlacement> game, TTable table, BitboardPosition start, int depth)
        where TPlacement : struct, IBitboardPlacement
        where TTable : struct, ITranspositionTable<BitboardPosition, int> =>
        GameTreeSearch.Value<BitboardGame<TPlacement>, UnreachedEvaluation<BitboardPosition>, MoveNumberOrder<BitboardPosition>,
            AlphaBetaCutoff<int>, TTable, BitboardPosition, int>(game, default, default, table, start, depth);

    private static BitboardGame<TPlacement> Game<TPlacement, TShape>()
        where TPlacement : struct, IBitboardPlacement
        where TShape : struct, IMnkShape => new(MnkGame<TShape>.Board, MnkGame<TShape>.Lines);

    // A position after random moves from the empty board that has not yet ended, drawn again while one has.
    private static BitboardPosition RandomOpening(BitboardGame<FreePlacement> game, Random random, int stones)
    {
        BitboardPosition position;

        do
        {
            position = default;

            for (var stone = 0; stone < stones && game.MoveCount(position) > 0; stone++)
            {
                position = game.Next(position, random.Next(game.MoveCount(position)));
            }
        }
        while (game.MoveCount(position) == 0);

        return position;
    }
}
