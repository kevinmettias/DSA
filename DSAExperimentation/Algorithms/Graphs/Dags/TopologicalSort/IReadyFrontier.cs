namespace DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort;

// Kahn's algorithm is correct under any release discipline: a node whose prerequisites are all ordered
// may be emitted next, and which ready node goes first is the only freedom the algorithm has. The
// discipline is therefore the axis that picks WHICH topological order comes out - a FIFO queue gives
// discovery order, a stack gives the most recently readied node first, a priority queue gives the order
// that ranks highest at every step (with a min order on labels, the lexicographically smallest
// topological order). The endpoint and priority contracts state those disciplines; this contract is the
// one question Kahn asks of all three, met by a struct adapter over each so the sort makes constrained
// calls, never interface dispatch.
/// <summary>The set of nodes ready to be ordered, handing them back in its own release discipline.</summary>
/// <typeparam name="TNode">The node type being ordered.</typeparam>
public interface IReadyFrontier<TNode>
{
    /// <summary>The number of ready nodes not yet taken.</summary>
    int Count { get; }

    /// <summary>Adds a node whose prerequisites have all been ordered.</summary>
    /// <param name="node">The node that became ready.</param>
    void Release(TNode node);

    /// <summary>Takes the ready node the discipline puts next.</summary>
    /// <param name="node">The node to order next, or <c>default</c> when none is ready.</param>
    /// <returns>true when a node was taken; false when none is ready.</returns>
    bool TryTakeNext(out TNode node);
}
