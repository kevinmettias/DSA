using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort;

// FIFO release: nodes are ordered in the order they became ready, the classic Kahn frontier.
/// <summary>A ready frontier that orders nodes first-ready, first-out, over any queue.</summary>
/// <typeparam name="TNode">The node type being ordered.</typeparam>
/// <typeparam name="TQueue">The queue holding the ready nodes.</typeparam>
/// <param name="queue">An empty queue the frontier fills and drains.</param>
public readonly struct QueueReadyFrontier<TNode, TQueue>(TQueue queue) : IReadyFrontier<TNode>
    where TQueue : class, IQueue<TNode>
{
    /// <summary>The number of ready nodes not yet taken.</summary>
    public int Count => queue.Count;

    /// <summary>Adds a node behind every node already ready.</summary>
    /// <param name="node">The node that became ready.</param>
    public void Release(TNode node) => queue.Enqueue(node);

    /// <summary>Takes the node that became ready earliest.</summary>
    /// <param name="node">The node to order next, or <c>default</c> when none is ready.</param>
    /// <returns>true when a node was taken; false when none is ready.</returns>
    public bool TryTakeNext(out TNode node) => queue.TryDequeue(out node);
}
