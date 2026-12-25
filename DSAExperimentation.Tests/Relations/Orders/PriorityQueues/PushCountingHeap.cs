using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Tests.Relations.Orders.PriorityQueues;

// A binary heap counting the pushes made into any instance, so QueueAsMeldableTests can read how many elements a meld
// moves; only that class uses it, and its tests run one at a time.
internal sealed class PushCountingHeap : IPriorityQueue<int, MinHeapOrder<int>>
{
    private readonly Heap<int, MinHeapOrder<int>> _heap = new();

    public static int Pushes { get; set; }

    public int Count => _heap.Count;

    public void Push(int item)
    {
        Pushes++;
        _heap.Push(item);
    }

    public bool TryPeek(out int item) => _heap.TryPeek(out item);

    public bool TryPop(out int item) => _heap.TryPop(out item);
}
