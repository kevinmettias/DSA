namespace DSAExperimentation.Relations.Orders.PriorityQueues;

// EntryOrder under the smallest-first order, which is what a search asks of its frontier: compare by priority only,
// ignoring which node it is attached to.
/// <summary>
/// A heap order on (Node, Priority) pairs that puts the lowest priority first, ignoring the node.
/// </summary>
public readonly struct ByPriorityOrder<TNode, TWeight> : IHeapOrder<(TNode Node, TWeight Priority)>
    where TWeight : IComparable<TWeight>
{
    public static bool HasPriority((TNode Node, TWeight Priority) candidate, (TNode Node, TWeight Priority) incumbent)
        => EntryOrder<TNode, TWeight, MinHeapOrder<TWeight>>.HasPriority(candidate, incumbent);
}
