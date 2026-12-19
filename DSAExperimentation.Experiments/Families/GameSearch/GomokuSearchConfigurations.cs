using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

// The Gomoku search experiment (program S; phase 5): on positions where the player to move has a forced win, alpha-beta
// with the threats tried first and the shifted open-lines evaluation against victory by continuous fours. The
// experiment has no generic contract suite of its own; its harness tests hold the arms to one another, so both
// configurations are admitted to the benchmark alone.
/// <summary>The Gomoku search family's configurations and their strategies.</summary>
[Family(typeof(GomokuSearchConfigurations.IGomokuSearchStrategy<>), Benchmark = "GomokuSearchBenchmarks")]
public static class GomokuSearchConfigurations
{
    private const string NoLawSuite = "the Gomoku search experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A Gomoku forced-win search strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IGomokuSearchStrategy<TSelf>
        where TSelf : struct, IGomokuSearchStrategy<TSelf>
    {
        /// <summary>Whether the player to move has a forced win.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="game">The game's board.</param>
        /// <param name="position">The position to judge.</param>
        /// <param name="depth">How deep the shortest win lies.</param>
        /// <returns>true when the player to move has a forced win; false otherwise.</returns>
        static abstract bool IsWon(TSelf strategy, InARowGame<GomokuBoard, KOrMore> game, Bitboard256Position position, int depth);
    }

    /// <summary>Alpha-beta with threats first, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("IsWonByAlphaBeta", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static AlphaBetaStrategy IsWonByAlphaBeta() => default;

    /// <summary>Victory by continuous fours.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("IsWonByContinuousFours", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ContinuousFoursStrategy IsWonByContinuousFours() => default;

    /// <summary>The alpha-beta strategy.</summary>
    public readonly struct AlphaBetaStrategy : IGomokuSearchStrategy<AlphaBetaStrategy>
    {
        /// <inheritdoc/>
        public static bool IsWon(AlphaBetaStrategy strategy, InARowGame<GomokuBoard, KOrMore> game, Bitboard256Position position, int depth) =>
            AlphaBeta.Value<
                InARowGame<GomokuBoard, KOrMore>, ShiftedOpenLinesEvaluation<GomokuBoard, KOrMore>,
                ThreatsFirstCells<GomokuBoard, KOrMore>, Bitboard256Position, int>(
                game, new(game), new(game), position, depth)
            > InARowGame<GomokuBoard, KOrMore>.WinValue / 2;
    }

    /// <summary>The continuous-fours strategy.</summary>
    public readonly struct ContinuousFoursStrategy : IGomokuSearchStrategy<ContinuousFoursStrategy>
    {
        /// <inheritdoc/>
        public static bool IsWon(ContinuousFoursStrategy strategy, InARowGame<GomokuBoard, KOrMore> game, Bitboard256Position position, int depth) =>
            ContinuousFours.TryFindWin(game, position, out _);
    }
}
