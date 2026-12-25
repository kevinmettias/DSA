using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Orders.PriorityQueues.Indexed;

// The decrease-key queue's configurations, each running IndexedPriorityQueueContractTests: IndexedHeap under
// both orders, ComposedIndexedHeap over binary and 4-ary shapes and over hashed and stamped positions, the scanned
// queue under both orders, and the AVL tree and the skip list read as queues (program S).
// Its configurations are generated from IndexedPriorityQueueConfigurations (phase 5), one per configuration
// declared Verified; this class keeps only what the suite's Create does not supply: the key capacity, the
// 4-ary branching factor, the chunk size and the stream the skip list draws its towers from.
[LawConfigurations(typeof(IndexedPriorityQueueConfigurations))]
public static partial class IndexedPriorityQueueContracts
{
    private const int Keys = 40;
    private const int Arity = 4;
    private const int ChunkBits = 3;
    private const int Seed = 61;

    private static Random Towers() => new(Seed);
}
