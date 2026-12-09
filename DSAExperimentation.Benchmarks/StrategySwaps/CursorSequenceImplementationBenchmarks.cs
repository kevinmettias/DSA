using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The cursor experiment (program S; ARCHITECTURE 21.10): one seeded editing session run through every implementation
// of ICursorSequence - the two stacks (the baseline), the indexed store, whose every edit shifts what follows, and the
// gap buffer. Each arm starts empty, so growth is in every row.
public class CursorSequenceImplementationBenchmarks
{
    private (EditOperation Operation, int Reach)[] _script = [];

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = EditScript.Build(Steps);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark(Baseline = true)]
    public long TwoStacks() => EditRun.Of(new CursorSequence<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long Indexed() => EditRun.Of(new ArrayCursorSequence<int>(), _script);

    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    [Benchmark]
    public long GapBuffer() => EditRun.Of(new GapBufferCursorSequence<int>(), _script);
}
