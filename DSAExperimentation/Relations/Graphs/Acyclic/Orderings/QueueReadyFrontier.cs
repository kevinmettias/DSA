using DSAExperimentation.DataStructures.Sequences.Deques.Queues;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// FIFO release: nodes are ordered in the order they became ready, the classic Kahn frontier. The queue must start empty
// - a node already in it would be ordered without ever having become ready - which the constructor checks.
/// <summary>A ready frontier that orders nodes first-ready, first-out, over any queue.</summary>
/// <typeparam name="TNode">The node type being ordered.</typeparam>
/// <typeparam name="TQueue">The queue holding the ready nodes.</typeparam>
public readonly struct QueueReadyFrontier<TNode, TQueue> : IReadyFrontier<TNode>
    where TQueue : class, IQueue<TNode>
{
    private const string NotEmptyMessage = "A ready frontier's queue must start empty.";

    private readonly TQueue _queue;

    /// <summary>The number of ready nodes not yet taken.</summary>
    public int Count => _queue.Count;

    /// <summary>Creates a frontier over an empty queue.</summary>
    /// <param name="queue">An empty queue the frontier fills and drains.</param>
    /// <exception cref="ArgumentException"><paramref name="queue"/> is not empty.</exception>
    public QueueReadyFrontier(TQueue queue)
    {
        ArgumentNullException.ThrowIfNull(queue);

        if (queue.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(queue));
        }

        _queue = queue;
    }

    /// <summary>Adds a node behind every node already ready.</summary>
    /// <param name="node">The node that became ready.</param>
    public void Release(TNode node) => _queue.Enqueue(node);

    /// <summary>Takes the node that became ready earliest.</summary>
    /// <param name="node">The node to order next, or <c>default</c> when none is ready.</param>
    /// <returns>true when a node was taken; false when none is ready.</returns>
    public bool TryTakeNext(out TNode node) => _queue.TryDequeue(out node);
}
