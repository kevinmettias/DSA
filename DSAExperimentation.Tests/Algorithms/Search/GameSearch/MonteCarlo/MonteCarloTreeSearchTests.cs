using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.MonteCarlo;
using DSAExperimentation.Domain.Games.Hex;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;
using DSAExperimentation.Domain.Games.PositionalGames.InARow.TicTacToe;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;
using DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.MonteCarlo;

// The search is held to negamax on games small enough to solve: from every position asked about, the
// move it plays most must be one that keeps the position's value. The seeds are fixed, so a run repeats
// exactly.
public sealed partial class MonteCarloTreeSearchTests
{
    private const int Seed = 20261224;
    private const double UsualExploration = 1.4;
    private const int LongEnough = 100;

    private static readonly MonteCarloBudget Budget = new(4000, LongEnough, UsualExploration);

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(14)]
    public void BestMove_TakeAwayFromAWonPile_LeavesAMultipleOfFour(int pile)
    {
        var chosen = Search<TakeAwayGame, int>(new(3), pile, Budget);

        Assert.Equal(0, (pile - (chosen.Move + 1)) % 4);
        Assert.True(chosen.Value > 0);
    }

    [Fact]
    public void BestMove_HexOn3x3_IsAnOpeningThatWins()
    {
        var game = new HexGame(new HexBoard(3));

        Assert.Contains(Search<HexGame, HexPosition>(game, default, Budget).Move, BestMoves.Of(game, default(HexPosition)));
    }

    // X on the corner: every reply but the centre loses, which needs the search to see four plies on.
    [Fact]
    public void BestMove_TicTacToeAfterACornerOpening_IsTheCentre()
    {
        var game = new InARowGame<TicTacToeBoard, KOrMore>(MnkGame<TicTacToeBoard>.Board);
        var corner = game.Next(default, 0);
        var scaled = Search<InARowGame<TicTacToeBoard, KOrMore>, Bitboard256Position>(
            game, corner, Budget with { Exploration = UsualExploration * InARowGame<TicTacToeBoard, KOrMore>.WinValue });

        Assert.Equal(MnkGame<TicTacToeBoard>.CellAt(1, 1), game.ChoiceOf(corner, scaled.Move));
    }

    [Fact]
    public void BestMove_LateQuartoPositions_KeepTheirValue()
    {
        var game = default(QuartoGame<ClassicQuarto>);
        var random = new Random(Seed);

        for (var trial = 0; trial < 12; trial++)
        {
            var state = Played(game, QuartoPosition.Start, 12, random);

            if (game.MoveCount(state) > 0)
            {
                Assert.Contains(Search<QuartoGame<ClassicQuarto>, QuartoPosition>(game, state, Budget).Move, BestMoves.Of(game, state));
            }
        }
    }

    [Fact]
    public void BestMove_TheSameSeed_IsTheSameSearch() =>
        Assert.Equal(
            Search<HexGame, HexPosition>(new(new HexBoard(4)), default, Budget with { Playouts = 200 }),
            Search<HexGame, HexPosition>(new(new HexBoard(4)), default, Budget with { Playouts = 200 }));

    // With one playout a move, each of the first MoveCount rounds must try a move of its own.
    [Fact]
    public void BestMove_AsManyPlayoutsAsMoves_TriesEachOnce() =>
        Assert.Equal(1, Search<HexGame, HexPosition>(new(new HexBoard(3)), default, Budget with { Playouts = 9 }).Playouts);

    [Fact]
    public void BestMove_PlayoutsOfNoLength_GoByTheEstimate()
    {
        // The estimate says a small pile is good for whoever must move from it, against the truth, so the
        // search that never plays on leaves the largest pile.
        var chosen = MonteCarloTreeSearch.BestMove<TakeAwayGame, UniformPlayout<int>, SmallPilesAreGood, int, int>(
            new(3), default, default, 20, new(3, 0, UsualExploration), new Random(Seed));

        Assert.Equal((0, -81.0), (chosen.Move, chosen.Value));
    }

    [Fact]
    public void BestMove_AGameThatScoresAsItGoes_CountsEveryGain()
    {
        // Two coins, 5 and 1: the first player takes 5 and the second 1, whatever the playouts do.
        var chosen = Search<EndPickGame, (int, int)>(new([5, 1]), (0, 1), Budget);

        Assert.Equal((0, 4.0), (chosen.Move, chosen.Value));
    }

    [Theory]
    [InlineData(0, 1, 1.0)]
    [InlineData(1, -1, 1.0)]
    [InlineData(1, 1, -1.0)]
    public void BestMove_ABudgetOutOfRange_Throws(int playouts, int plies, double exploration) =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Search<TakeAwayGame, int>(new(3), 5, new(playouts, plies, exploration)));

    [Fact]
    public void BestMove_AFinishedGame_Throws() =>
        Assert.Throws<ArgumentException>(() => Search<TakeAwayGame, int>(new(3), 0, Budget));

    private static MonteCarloMove Search<TGame, TState>(TGame game, TState start, MonteCarloBudget budget)
        where TGame : struct, IAlternatingGame<TState, int> =>
        MonteCarloTreeSearch.BestMove<TGame, UniformPlayout<TState>, EvenEstimate<TState, int>, TState, int>(
            game, default, default, start, budget, new Random(Seed));

    private static TState Played<TGame, TState>(TGame game, TState start, int plies, Random random)
        where TGame : struct, IAlternatingGame<TState, int>
    {
        var state = start;

        for (var ply = 0; ply < plies && game.MoveCount(state) > 0; ply++)
        {
            state = game.Next(state, random.Next(game.MoveCount(state)));
        }

        return state;
    }

    private readonly struct SmallPilesAreGood : IStaticEvaluation<int, int>
    {
        public int Evaluate(int state) => 100 - state;
    }
}
