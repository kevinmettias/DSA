using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort;

// Priority release: among the ready nodes, the one TPriority ranks highest is ordered next. Because a
// node only becomes ready by ordering others, choosing the highest-ranked ready node at every step
// yields the topological order that is smallest under TPriority's ranking, compared position by
// position - with a min order on labels, the lexicographically smallest topological order.
/// <summary>A ready frontier that orders the highest-priority ready node first, over any priority queue.</summary>
/// <typeparam name="TNode">The node type being ordered.</typeparam>
/// <typeparam name="TPriority">The rule that ranks ready nodes.</typeparam>
/// <typeparam name="TQueue">The priority queue holding the ready nodes.</typeparam>
/// <param name="queue">An empty priority queue the frontier fills and drains.</param>
public readonly struct PriorityReadyFrontier<TNode, TPriority, TQueue>(TQueue queue) : IReadyFrontier<TNode>
    where TPriority : struct, IHeapOrder<TNode>
    where TQueue : class, IPriorityQueue<TNode, TPriority>
{
    /// <summary>The number of ready nodes not yet taken.</summary>
    public int Count => queue.Count;

    /// <summary>Adds a node, ranked by <c>TPriority</c>.</summary>
    /// <param name="node">The node that became ready.</param>
    public void Release(TNode node) => queue.Push(node);

    /// <summary>Takes the ready node <c>TPriority</c> ranks highest.</summary>
    /// <param name="node">The node to order next, or <c>default</c> when none is ready.</param>
    /// <returns>true when a node was taken; false when none is ready.</returns>
    public bool TryTakeNext(out TNode node) => queue.TryPop(out node);
}
