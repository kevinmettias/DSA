using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Devices.Locks;
using DSAExperimentation.Domain.Mathematics.Numerals;
using DSAExperimentation.LeetCode.Solutions.OpenTheLock;
using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.States;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One lock space searched two ways: the reference StateNode per kept combination, whose children
// StateTopology reads from successor lists built with the graph, and the value vertex - the
// combination string itself - over StateSpaceVertices, whose children StateSpaceSuccessors writes into
// the one buffer the space sizes and whose visited set is DenseVertexSet's bool array keyed by the
// combination's rank. The map arms answer the distance to "5555" in the map each search built, and the
// search arms answer the same distance from the early-stopping walk, so all four answer one question.
// Both representations are built in setup, as the consumers' own benchmarks build theirs, so the row
// is the searches' cost; P2.7-W2 judges it. The target is the farthest corner, twenty clicks from
// "0000", so each walk covers most of the 10,000 combinations before the map or the target is done.
public class StateSpaceWalkBenchmarks
{
    private StateNode<string> _start = null!;

    private StateNode<string> _target = null!;

    private StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> _successors;

    private StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>> _vertices;

    [GlobalSetup]
    public void Setup()
    {
        var space = new LockTurns<FourDigitLock, DecimalDigits>();
        var filter = new EveryState<string>();
        var graph = StateGraph<string>.Build(space, filter, ProcessIndependentStringComparer.Instance);

        _start = NodeOf(graph, LockStart.Combination);
        _target = NodeOf(graph, LockScenario.FarthestTarget);
        _successors = new StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>(space, filter);
        _vertices = new StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>(
            space, filter, ProcessIndependentStringComparer.Instance);
    }

    private static StateNode<string> NodeOf(StateGraph<string> graph, string state) =>
        graph.TryGetNode(state, out var node) ? node : Missing(state);

    private static StateNode<string> Missing(string state) =>
        throw new InvalidOperationException($"The lock graph keeps no node for {state}.");

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public int ReferenceMap() =>
        BreadthFirstDistances.From<StateNode<string>, StateTopology<string>, ListChildren<StateNode<string>>>(_start)[_target];

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int ValueMap() =>
        BreadthFirstDistances.From<
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
            string,
            StateChildren<string>>(_successors, _vertices, LockStart.Combination)[LockScenario.FarthestTarget];

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int? ReferenceSearch() =>
        BreadthFirstDistances.To<StateNode<string>, StateTopology<string>, ListChildren<StateNode<string>>>(_start, _target);

    [BenchmarkScope(BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public int? ValueSearch() =>
        BreadthFirstDistances.To<
            StateSpaceSuccessors<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
            StateSpaceVertices<string, LockTurns<FourDigitLock, DecimalDigits>, EveryState<string>>,
            string,
            StateChildren<string>>(_successors, _vertices, LockStart.Combination, LockScenario.FarthestTarget);
}
