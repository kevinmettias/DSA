using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Experiments.Families.GameSearch;

// The retrograde-analysis experiment (program S; phase 5): one take-away game valued twice by one backward induction -
// with the predecessors laid out in two flat arrays, RetrogradeAnalysis's shipped form, and with each position's
// predecessors read from the shared ReversedSuccessors, both over the game's moves between position numbers. The first
// keeps the name it was measured under, from when the solver laid the arrays out itself; CompressedPredecessors does it
// now. The experiment has no generic
// contract suite of its own; its harness tests hold the arms to one another, so both configurations are admitted to the
// benchmark alone.
/// <summary>The retrograde-analysis family's configurations and their solve strategies.</summary>
[Family(typeof(RetrogradeAnalysisConfigurations.IRetrogradeStrategy<>), Benchmark = "RetrogradeAnalysisBenchmarks")]
public static class RetrogradeAnalysisConfigurations
{
    private const string NoLawSuite = "the retrograde-analysis experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>A retrograde-analysis strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IRetrogradeStrategy<TSelf>
        where TSelf : struct, IRetrogradeStrategy<TSelf>
    {
        /// <summary>Solves the game by backward induction.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="game">The game to solve.</param>
        /// <returns>The solved game.</returns>
        static abstract SolvedGame Solve(TSelf strategy, TakeAwayGame game);
    }

    /// <summary>The predecessors in two flat arrays, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("HandLaidPredecessors", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Reason = NoLawSuite)]
    public static HandLaidPredecessorsStrategy HandLaidPredecessors() => default;

    /// <summary>The shared ReversedSuccessors over the game's moves.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ReversedSuccessors", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Reason = NoLawSuite)]
    public static ReversedSuccessorsStrategy ReversedSuccessors() => default;

    /// <summary>The strategy that reads the predecessors from two flat arrays.</summary>
    public readonly struct HandLaidPredecessorsStrategy : IRetrogradeStrategy<HandLaidPredecessorsStrategy>
    {
        /// <inheritdoc/>
        public static SolvedGame Solve(HandLaidPredecessorsStrategy strategy, TakeAwayGame game) =>
            RetrogradeAnalysis.Solve<TakeAwayGame, int>(game);
    }

    /// <summary>The reversed-successors strategy.</summary>
    public readonly struct ReversedSuccessorsStrategy : IRetrogradeStrategy<ReversedSuccessorsStrategy>
    {
        /// <inheritdoc/>
        public static SolvedGame Solve(ReversedSuccessorsStrategy strategy, TakeAwayGame game) =>
            RetrogradeAnalysis.SolveByPredecessors<TakeAwayGame, int>(game);
    }

    // A pile of stones where a turn takes one to `most`, under normal play: a position is the pile,
    // numbered by its size, so the game's own numbering is the dense identity the view indexes by.
    /// <summary>A take-away game where a turn removes one to <paramref name="most"/> stones from the pile.</summary>
    /// <param name="most">The most stones one move may remove.</param>
    /// <param name="largestPile">The largest pile size, the positions running from zero through it.</param>
    public readonly struct TakeAwayGame(int most, int largestPile) : IGameGraph<int>
    {
        int IGameGraph<int>.PositionCount => largestPile + 1;

        int IGameGraph<int>.PositionAt(int index) => index;

        int IGameGraph<int>.IndexOf(int position) => position;

        int ITransition<int>.MoveCount(int position) => Math.Min(position, most);

        int ITransition<int>.Next(int position, int move) => position - (move + 1);

        GameOutcome IGameGraph<int>.OutcomeWhenOver(int position) => GameOutcome.Loss;
    }
}
