using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

// The Connect Four search experiment (program S; phase 5): plain negamax, alpha-beta in the game's order, alpha-beta
// with the centre-first column order, and iterative deepening with a transposition table, all valuing the same
// position to the same depth with the same open-lines evaluation. The experiment has no generic contract suite of its
// own; its harness tests hold the arms to one another, so its configurations are admitted to the benchmark alone.
/// <summary>The Connect Four search family's configurations and their search strategies.</summary>
[Family(typeof(ConnectFourSearchConfigurations.IConnectFourStrategy<>), Benchmark = "ConnectFourSearchBenchmarks")]
public static class ConnectFourSearchConfigurations
{
    private const string NoLawSuite = "the Connect Four search experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A Connect Four valuation strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IConnectFourStrategy<TSelf>
        where TSelf : struct, IConnectFourStrategy<TSelf>
    {
        /// <summary>Values the position to the given depth.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="game">The game's board and lines.</param>
        /// <param name="evaluation">The open-lines evaluation.</param>
        /// <param name="position">The position to value.</param>
        /// <param name="depth">How many plies deep to search.</param>
        /// <returns>The position's value.</returns>
        static abstract int Value(
            TSelf strategy,
            BitboardGame<Gravity<ConnectFourBoard>> game,
            OpenLinesEvaluation evaluation,
            BitboardPosition position,
            int depth);
    }

    /// <summary>Plain negamax, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("PlainNegamax", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static PlainNegamaxStrategy PlainNegamax() => default;

    /// <summary>Alpha-beta trying moves left to right.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("AlphaBetaLeftToRight", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static AlphaBetaLeftToRightStrategy AlphaBetaLeftToRight() => default;

    /// <summary>Alpha-beta trying the centre column first.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("AlphaBetaCentreFirst", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static AlphaBetaCentreFirstStrategy AlphaBetaCentreFirst() => default;

    /// <summary>Iterative deepening with a transposition table.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("DeepeningWithTable", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static DeepeningWithTableStrategy DeepeningWithTable() => default;

    /// <summary>The plain negamax strategy.</summary>
    public readonly struct PlainNegamaxStrategy : IConnectFourStrategy<PlainNegamaxStrategy>
    {
        /// <inheritdoc/>
        public static int Value(
            PlainNegamaxStrategy strategy,
            BitboardGame<Gravity<ConnectFourBoard>> game,
            OpenLinesEvaluation evaluation,
            BitboardPosition position,
            int depth) =>
            Negamax.ValueToDepth<
                BitboardGame<Gravity<ConnectFourBoard>>, OpenLinesEvaluation, BitboardPosition, int>(
                game, evaluation, position, depth);
    }

    /// <summary>The alpha-beta left-to-right strategy.</summary>
    public readonly struct AlphaBetaLeftToRightStrategy : IConnectFourStrategy<AlphaBetaLeftToRightStrategy>
    {
        /// <inheritdoc/>
        public static int Value(
            AlphaBetaLeftToRightStrategy strategy,
            BitboardGame<Gravity<ConnectFourBoard>> game,
            OpenLinesEvaluation evaluation,
            BitboardPosition position,
            int depth) =>
            AlphaBeta.Value<
                BitboardGame<Gravity<ConnectFourBoard>>, OpenLinesEvaluation,
                MoveNumberOrder<BitboardPosition>, BitboardPosition, int>(
                game, evaluation, default, position, depth);
    }

    /// <summary>The alpha-beta centre-first strategy.</summary>
    public readonly struct AlphaBetaCentreFirstStrategy : IConnectFourStrategy<AlphaBetaCentreFirstStrategy>
    {
        /// <inheritdoc/>
        public static int Value(
            AlphaBetaCentreFirstStrategy strategy,
            BitboardGame<Gravity<ConnectFourBoard>> game,
            OpenLinesEvaluation evaluation,
            BitboardPosition position,
            int depth) =>
            AlphaBeta.Value<
                BitboardGame<Gravity<ConnectFourBoard>>, OpenLinesEvaluation,
                CentreFirstColumns<ConnectFourBoard>, BitboardPosition, int>(
                game, evaluation, new(game), position, depth);
    }

    /// <summary>The iterative deepening with table strategy.</summary>
    public readonly struct DeepeningWithTableStrategy : IConnectFourStrategy<DeepeningWithTableStrategy>
    {
        /// <inheritdoc/>
        public static int Value(
            DeepeningWithTableStrategy strategy,
            BitboardGame<Gravity<ConnectFourBoard>> game,
            OpenLinesEvaluation evaluation,
            BitboardPosition position,
            int depth) =>
            AlphaBeta.BestMoveByDeepening<
                BitboardGame<Gravity<ConnectFourBoard>>, OpenLinesEvaluation,
                CentreFirstColumns<ConnectFourBoard>, BitboardPosition, int>(
                game, evaluation, new(game), position, depth).Value;
    }
}
