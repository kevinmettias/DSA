using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;
using DSAExperimentation.Relations.Orders.PriorityQueues;
using DSAExperimentation.Relations.Orders.PriorityQueues.Indexed;
using Entry = DSAExperimentation.Relations.Orders.PriorityQueues.Indexed.QueuedEntry<string, int, DSAExperimentation.Relations.Orders.PriorityQueues.MaxHeapOrder<int>>;

namespace DSAExperimentation.Tests.Relations.Orders.PriorityQueues.Indexed;

// The contract suite holds the queue's answers. What is this one's own: keys of equal priority leave in the order they
// entered, a changed priority leaves no second entry behind, and the set it is given must be empty.
public sealed partial class OrderedSetAsIndexedQueueTests
{
    [Fact]
    public void TryPop_KeysOfOnePriority_LeaveInTheOrderTheyEntered()
    {
        var queue = Queue(new());
        queue.Push("a", 1);
        queue.Push("b", 1);
        queue.Push("c", 2);
        queue.Update("a", 1);

        Assert.Equal(["c", "b", "a"], Drained(queue));
    }

    [Fact]
    public void Update_AHeldKey_LeavesOneEntryOfIt()
    {
        var entries = new AvlTree<Entry>();
        var queue = Queue(entries);
        queue.Push("a", 1);

        queue.Update("a", 5);

        Assert.Equal((1, 5), (entries.Count, queue.PriorityOf("a")));
    }

    [Fact]
    public void Constructor_ASetHoldingAnEntry_Throws()
    {
        var entries = new AvlTree<Entry>();
        entries.Insert(new("a", 1, 0));

        Assert.Throws<ArgumentException>(() => Queue(entries));
    }

    private static OrderedSetAsIndexedQueue<string, int, MaxHeapOrder<int>, AvlTree<Entry>> Queue(AvlTree<Entry> entries) => new(entries);

    private static List<string> Drained(OrderedSetAsIndexedQueue<string, int, MaxHeapOrder<int>, AvlTree<Entry>> queue)
    {
        var keys = new List<string>();

        while (queue.TryPop(out var key, out _))
        {
            keys.Add(key);
        }

        return keys;
    }
}
