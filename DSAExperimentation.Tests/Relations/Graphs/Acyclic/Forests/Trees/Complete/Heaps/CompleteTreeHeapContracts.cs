using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// The binary-heap contract's configurations, each running CompleteTreeHeapContractTests (program S, R4):
// the fully composed heap under each of its four sifts over two storages, the heap with the maintenance
// eliminated, the heap with shape and maintenance eliminated over fixed and segmented storage, the heap
// with storage eliminated too, and the dedicated integer heap with every axis eliminated. Each declares
// ICompleteTreeHeap<int, TOrder, BinaryHeapIndex> itself; none is wrapped.
// Its configurations are generated from CompleteTreeHeapConfigurations (phase 5), one per configuration
// declared Verified; this class keeps only what the suite's Create does not supply: the segment size bits
// the segmented buffers take.
[LawConfigurations(typeof(CompleteTreeHeapConfigurations))]
public static partial class CompleteTreeHeapContracts
{
    private const int ChunkBits = 3;
}
