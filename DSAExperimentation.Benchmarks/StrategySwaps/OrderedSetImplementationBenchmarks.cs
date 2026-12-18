using DSAExperimentation.Algorithms.Associative;
using DSAExperimentation.DataStructures.Capabilities.OrderedSets;
using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.OrderedSets;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The ordered-set experiment (program S; ARCHITECTURE 21.10): one seeded stream of insertions and deletions, two in
// three insertions, through OrderedSetReadings over the removable ordered sets - the AVL tree (the baseline), the AVL
// tree with its order a struct comparer, the unbalanced search tree, the treap, the skip list and the sorted array -
// with values drawn at random and in ascending order, the order that degenerates the unbalanced tree into a list. Each
// row builds its set inside the timed call; the unbalanced tree and the sorted array cost O(n) an ascending operation,
// which bounds the sizes. The composed search tree (R6) runs as three configurations, each beside the dedicated tree it
// configures and under that tree's comparer - AVL over the struct comparer, the unbalanced tree and the treap over the
// comparer object, the treap from the same seed - so each pair differs only in the composition.
// Its arms are generated from OrderedSetConfigurations (phase 5): one per configuration declared benchmarked, each
// Arm over the set, the declared baseline marked so; this class keeps the workload.
[ArmConfigurations(typeof(OrderedSetConfigurations))]
public partial class OrderedSetImplementationBenchmarks
{
    private const int Seed = 2034;
    private const int Kinds = 3;
    private const int TreeSeed = 19;

    private (int Value, bool Deletes)[] _operations = [];

    [Params(InsertionOrder.Random, InsertionOrder.Ascending)]
    public InsertionOrder Order { get; set; }

    [Params(1_000, 10_000)]
    public int Operations { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        var inserted = new List<int>();
        _operations = new (int Value, bool Deletes)[Operations];

        for (var operation = 0; operation < Operations; operation++)
        {
            _operations[operation] = NextOperation(random, inserted, operation);
        }
    }

    // Two in three operations insert - the next value in order, or a random one - and the third deletes a value
    // inserted before, which may already be gone.
    private (int Value, bool Deletes) NextOperation(Random random, List<int> inserted, int operation)
    {
        if (inserted.Count > 0 && random.Next(Kinds) == 0)
        {
            return (inserted[random.Next(inserted.Count)], true);
        }

        var value = Order == InsertionOrder.Ascending ? operation : random.Next(Operations * Kinds);
        inserted.Add(value);
        return (value, false);
    }

    [ArmTemplate]
    [BenchmarkScope(BenchmarkScope.Preparation | BenchmarkScope.Execution | BenchmarkScope.Output)]
    private long[] Arm<TSet>(TSet configuration)
        where TSet : IRemovableOrderedSet<int> =>
        OrderedSetReadings.SpreadsAfterEach(configuration, _operations);
}
