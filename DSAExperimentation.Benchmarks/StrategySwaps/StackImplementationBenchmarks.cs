using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Sequences;
using DsaStack = DSAExperimentation.DataStructures.Sequences.Deques.Stacks.Stack<int>;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The stack experiment (program S; ARCHITECTURE 21.10): one script of pushes and pops over every implementation
// of IStack through one generic loop - a deque restricted to a stack over the circular and the linked deque, and
// the array, linked and bounded stacks - against the same loop written over Stack directly, the baseline. The
// bounded stack is given room for the whole script, so it never refuses.
// Its arms are generated from StackConfigurations (phase 5): contract configurations through the generic Arm template
// and the direct baseline through the non-generic Direct template, the declared baseline marked so.
[ArmConfigurations(typeof(StackConfigurations))]
public partial class StackImplementationBenchmarks
{
    private int[] _script = null!;

    [Params(1_000, 100_000)]
    public int Steps { get; set; }

    [GlobalSetup]
    public void Setup() => _script = InsertRemoveScript.Build(Steps);

    private int RoomForAScript => _script.Length;

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Arm<TStack>(TStack configuration)
        where TStack : IStack<int> =>
        SequenceRuns.OfStack(configuration, _script);

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private List<int> Direct(DsaStack configuration) =>
        SequenceRuns.DirectOverStack(configuration, _script);
}
