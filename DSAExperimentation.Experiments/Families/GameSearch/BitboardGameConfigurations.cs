using DSAExperimentation.Algorithms.Search.GameSearch;
using DSAExperimentation.Algorithms.Search.GameSearch.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames;
using DSAExperimentation.Domain.Games.PositionalGames.InARow;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.GameSearch;

// The bitboard game experiment (program S; phase 5): the two forms of IBitboardGame on the same board - BitboardGame,
// the mask template, against InARowGame, the strategy that shifts 256-bit line masks - under the same alpha-beta, in
// the game's own move order, to the same depth from the same position. The experiment has no generic contract suite of
// its own; its harness tests hold the arms to one another, so both configurations are admitted to the benchmark alone.
/// <summary>The bitboard game family's configurations and their strategies.</summary>
[Family(typeof(BitboardGameConfigurations.IBitboardGameStrategy<>), Benchmark = "BitboardGameBenchmarks")]
public static class BitboardGameConfigurations
{
    private const string NoLawSuite = "the bitboard game experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A bitboard game valuation strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IBitboardGameStrategy<TSelf>
        where TSelf : struct, IBitboardGameStrategy<TSelf>
    {
        /// <summary>Values the position through this game form to the given depth.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="setMasks">The mask-template game.</param>
        /// <param name="setEvaluation">The mask game's evaluation.</param>
        /// <param name="setPosition">The mask game's position.</param>
        /// <param name="shifts">The line-shifting game.</param>
        /// <param name="shiftedPosition">The shifting game's position.</param>
        /// <param name="depth">How many plies deep to search.</param>
        /// <returns>The position's value.</returns>
        static abstract int Value(
            TSelf strategy,
            BitboardGame<FreePlacement> setMasks,
            OpenLinesEvaluation setEvaluation,
            BitboardPosition setPosition,
            InARowGame<ConnectFourBoard, KOrMore> shifts,
            Bitboard256Position shiftedPosition,
            int depth);
    }

    /// <summary>The mask-template game, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("SetMasks", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static SetMasksStrategy SetMasks() => default;

    /// <summary>The line-shifting game.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("Shifts", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ShiftsStrategy Shifts() => default;

    /// <summary>The mask-template strategy.</summary>
    public readonly struct SetMasksStrategy : IBitboardGameStrategy<SetMasksStrategy>
    {
        /// <inheritdoc/>
        public static int Value(
            SetMasksStrategy strategy,
            BitboardGame<FreePlacement> setMasks,
            OpenLinesEvaluation setEvaluation,
            BitboardPosition setPosition,
            InARowGame<ConnectFourBoard, KOrMore> shifts,
            Bitboard256Position shiftedPosition,
            int depth) =>
            AlphaBeta.Value<
                BitboardGame<FreePlacement>, OpenLinesEvaluation, MoveNumberOrder<BitboardPosition>,
                BitboardPosition, int>(setMasks, setEvaluation, default, setPosition, depth);
    }

    /// <summary>The line-shifting strategy.</summary>
    public readonly struct ShiftsStrategy : IBitboardGameStrategy<ShiftsStrategy>
    {
        /// <inheritdoc/>
        public static int Value(
            ShiftsStrategy strategy,
            BitboardGame<FreePlacement> setMasks,
            OpenLinesEvaluation setEvaluation,
            BitboardPosition setPosition,
            InARowGame<ConnectFourBoard, KOrMore> shifts,
            Bitboard256Position shiftedPosition,
            int depth) =>
            AlphaBeta.Value<
                InARowGame<ConnectFourBoard, KOrMore>,
                ShiftedOpenLinesEvaluation<ConnectFourBoard, KOrMore>,
                MoveNumberOrder<Bitboard256Position>, Bitboard256Position, int>(
                shifts, new(shifts), default, shiftedPosition, depth);
    }
}
