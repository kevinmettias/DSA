using DSAExperimentation.Relations.Orders.PriorityQueues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;

// HeapWindow's entries ordered by their keys alone (program S): a key order lifted to the window's (position, key)
// entries, the way ByPriorityOrder lifts a weight order to a search's (node, priority) pairs.
internal readonly struct WindowEntryOrder<Key, TOrder> : IHeapOrder<(int Position, Key Key)>
    where TOrder : struct, IHeapOrder<Key>
{
    public static bool HasPriority((int Position, Key Key) candidate, (int Position, Key Key) incumbent) =>
        TOrder.HasPriority(candidate.Key, incumbent.Key);
}
