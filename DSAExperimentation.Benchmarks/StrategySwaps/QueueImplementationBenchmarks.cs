using DSAExperimentation.DataStructures.Sequences.Deques.Queues;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;
using DsaQueue = DSAExperimentation.DataStructures.Sequences.Deques.Queues.Queue<int>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The queue experiment (program S; ARCHITECTURE 21.10): one script of enqueues and dequeues over every
// implementation of IQueue through one generic loop - a deque restricted to a queue over the circular and the
// linked deque, a queue composed from two array or two linked stacks, and the circular and linked queues - against
// the same loop written over Queue directly, the baseline, so the contract's dispatch is a row of its own. Each
// arm builds its structure empty, so growth is in every row.
// Its arms are generated from QueueConfigurations (phase 5): contract configurations through the generic Arm template
// and the direct baseline through the non-generic Direct template, the declared baseline marked so.
[ArmConfigurations(typeof(QueueConfigurations))]
public partial class QueueImplementationBenchmarks
{
    private int[] _script = null!;

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = InsertRemoveScript.Build(Steps);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Arm<TQueue>(TQueue configuration)
        where TQueue : IQueue<int> =>
        SequenceRuns.OfQueue(configuration, _script);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Direct(DsaQueue configuration) =>
        SequenceRuns.DirectOverQueue(configuration, _script);
}
