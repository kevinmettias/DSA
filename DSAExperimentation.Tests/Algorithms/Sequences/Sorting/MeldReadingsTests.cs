using DSAExperimentation.Algorithms.Sequences.Sorting;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Algorithms.Sequences.Sorting;

// The tournament melds pairs, then pairs of pairs, so an odd number of runs leaves a queue unpaired in a round that a
// later round must still collect; the cases cover three and five runs, no runs, and both orders.
public sealed partial class MeldReadingsTests
{
    private static readonly IReadOnlyList<int>[] FiveRuns = [[1, 9], [4], [2, 8, 15], [], [3, 7]];

    [Fact]
    public void MergedRuns_ThreeRuns_ReleasesTheirUnionInOrder() =>
        Assert.Equal([1, 2, 3, 4, 5, 6], MeldReadings.MergedRuns<SkewHeap<int, MinHeapOrder<int>>, int, MinHeapOrder<int>>([[1, 4], [2, 6], [3, 5]]));

    [Fact]
    public void MergedRuns_UnderTheMaximumOrder_ReleasesLargestFirst() =>
        Assert.Equal([15, 9, 8, 7, 4, 3, 2, 1], MeldReadings.MergedRuns<BinomialHeap<int, MaxHeapOrder<int>>, int, MaxHeapOrder<int>>(FiveRuns));

    [Fact]
    public void MeldedRuns_FiveRuns_CollectsTheUnpairedQueue() =>
        Assert.Equal(8, MeldReadings.MeldedRuns<PairingHeap<int, MinHeapOrder<int>>, int, MinHeapOrder<int>>(FiveRuns).Count);

    [Fact]
    public void MeldedRuns_NoRuns_IsEmpty() =>
        Assert.Equal(0, MeldReadings.MeldedRuns<LeftistHeap<int, MinHeapOrder<int>>, int, MinHeapOrder<int>>([]).Count);
}
