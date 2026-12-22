using DSAExperimentation.Algorithms.Graphs.ShortestPaths;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.States;
using DSAExperimentation.Domain.Devices.Locks;
using DSAExperimentation.Domain.Mathematics.Algebra.Numerals;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The state-space walk experiment (program S; phase 5): one lock space searched through the reference StateNode graph
// and through the value vertex over StateSpaceVertices, each by its whole-map breadth-first reading and by the
// early-stopping search, so all four arms answer the same distance. The experiment has no generic contract suite of
// its own; its harness tests hold the arms to one another, so its configurations are admitted to the benchmark alone.
/// <summary>The state-space walk family's configurations and their search strategies.</summary>
[Family(typeof(StateSpaceWalkConfigurations.IStateSpaceStrategy), Benchmark = "StateSpaceWalkBenchmarks")]
public static class StateSpaceWalkConfigurations
{
    private const string NoLawSuite = "the state-space walk experiment has no generic law suite; its harness tests hold the arms to one another";

    /// <summary>The shared marker of the state-space walk strategies.</summary>
    public interface IStateSpaceStrategy;

    /// <summary>A whole-map state-space search strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IStateSpaceMapStrategy<TSelf> : IStateSpaceStrategy
        where TSelf : struct, IStateSpaceMapStrategy<TSelf>
    {
        /// <summary>Builds the whole distance map and answers the target's distance.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="start">The reference start node.</param>
        /// <param name="target">The reference target node.</param>
        /// <param name="successors">The value successors.</param>
        /// <param name="vertices">The value vertices.</param>
        /// <param name="startState">The start state.</param>
        /// <param name="targetState">The target state.</param>
        /// <returns>The distance to the target.</returns>
        static abstract int Map(
            TSelf strategy,
            StateNode<string> start,
            StateNode<string> target,
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> successors,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> vertices,
            string startState,
            string targetState);
    }

    /// <summary>An early-stopping state-space search strategy.</summary>
    /// <typeparam name="TSelf">The strategy type itself.</typeparam>
    public interface IStateSpaceSearchStrategy<TSelf> : IStateSpaceStrategy
        where TSelf : struct, IStateSpaceSearchStrategy<TSelf>
    {
        /// <summary>Searches from the start to the target, stopping when the target is reached.</summary>
        /// <param name="strategy">The strategy value.</param>
        /// <param name="start">The reference start node.</param>
        /// <param name="target">The reference target node.</param>
        /// <param name="successors">The value successors.</param>
        /// <param name="vertices">The value vertices.</param>
        /// <param name="startState">The start state.</param>
        /// <param name="targetState">The target state.</param>
        /// <returns>The distance to the target, or null when unreachable.</returns>
        static abstract int? Search(
            TSelf strategy,
            StateNode<string> start,
            StateNode<string> target,
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> successors,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> vertices,
            string startState,
            string targetState);
    }

    /// <summary>The reference map reading, the baseline.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ReferenceMap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Baseline = true, Template = "Map", Reason = NoLawSuite)]
    public static ReferenceMapStrategy ReferenceMap() => default;

    /// <summary>The value map reading.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ValueMap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Template = "Map", Reason = NoLawSuite)]
    public static ValueMapStrategy ValueMap() => default;

    /// <summary>The reference early-stopping search.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ReferenceSearch", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Template = "Search", Reason = NoLawSuite)]
    public static ReferenceSearchStrategy ReferenceSearch() => default;

    /// <summary>The value early-stopping search.</summary>
    /// <returns>The strategy value.</returns>
    [Configuration("ValueSearch", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Admitted, Benchmarked = true, Template = "Search", Reason = NoLawSuite)]
    public static ValueSearchStrategy ValueSearch() => default;

    /// <summary>The reference map strategy.</summary>
    public readonly struct ReferenceMapStrategy : IStateSpaceMapStrategy<ReferenceMapStrategy>
    {
        /// <inheritdoc/>
        public static int Map(
            ReferenceMapStrategy strategy,
            StateNode<string> start,
            StateNode<string> target,
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> successors,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> vertices,
            string startState,
            string targetState) =>
            BreadthFirstDistances.From<StateNode<string>, StateTopology<string>, ListChildren<StateNode<string>>>(start)[target];
    }

    /// <summary>The value map strategy.</summary>
    public readonly struct ValueMapStrategy : IStateSpaceMapStrategy<ValueMapStrategy>
    {
        /// <inheritdoc/>
        public static int Map(
            ValueMapStrategy strategy,
            StateNode<string> start,
            StateNode<string> target,
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> successors,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> vertices,
            string startState,
            string targetState) =>
            BreadthFirstDistances.From<
                StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
                StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
                string,
                StateChildren<string>>(successors, vertices, startState)[targetState];
    }

    /// <summary>The reference search strategy.</summary>
    public readonly struct ReferenceSearchStrategy : IStateSpaceSearchStrategy<ReferenceSearchStrategy>
    {
        /// <inheritdoc/>
        public static int? Search(
            ReferenceSearchStrategy strategy,
            StateNode<string> start,
            StateNode<string> target,
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> successors,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> vertices,
            string startState,
            string targetState) =>
            BreadthFirstDistances.To<StateNode<string>, StateTopology<string>, ListChildren<StateNode<string>>>(start, target);
    }

    /// <summary>The value search strategy.</summary>
    public readonly struct ValueSearchStrategy : IStateSpaceSearchStrategy<ValueSearchStrategy>
    {
        /// <inheritdoc/>
        public static int? Search(
            ValueSearchStrategy strategy,
            StateNode<string> start,
            StateNode<string> target,
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> successors,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> vertices,
            string startState,
            string targetState) =>
            BreadthFirstDistances.To<
                StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
                StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
                string,
                StateChildren<string>>(successors, vertices, startState, targetState);
    }
}
