using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.PriorityQueues;

// The decrease-key queue's configurations, each running IndexedPriorityQueueContractTests: IndexedHeap under
// both orders, KeyedIndexedHeap over hashed and over stamped dense maps, the general tree heap over binary and
// 4-ary shapes, and the scanned queue under both orders (program S).
// Its configurations are generated from IndexedPriorityQueueConfigurations (phase 5), one per configuration
// declared Verified; this class keeps only what the suite's Create does not supply: the key capacity and the
// 4-ary branching factor and chunk size the configurations take.
[LawConfigurations(typeof(IndexedPriorityQueueConfigurations))]
public static partial class IndexedPriorityQueueContracts
{
    private const int Keys = 40;
    private const int Arity = 4;
    private const int ChunkBits = 3;
}
