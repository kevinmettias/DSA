using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Algorithms.Graphs.Dags.TopologicalSort;

// LIFO release: the node readied last is ordered first, so the sort follows one chain of newly
// released nodes as far as it goes before returning to older ones.
/// <summary>A ready frontier that orders nodes last-ready, first-out, over any stack.</summary>
/// <typeparam name="TNode">The node type being ordered.</typeparam>
/// <typeparam name="TStack">The stack holding the ready nodes.</typeparam>
/// <param name="stack">An empty stack the frontier fills and drains.</param>
public readonly struct StackReadyFrontier<TNode, TStack>(TStack stack) : IReadyFrontier<TNode>
    where TStack : class, IStack<TNode>
{
    /// <summary>The number of ready nodes not yet taken.</summary>
    public int Count => stack.Count;

    /// <summary>Adds a node ahead of every node already ready.</summary>
    /// <param name="node">The node that became ready.</param>
    public void Release(TNode node) => stack.Push(node);

    /// <summary>Takes the node that became ready last.</summary>
    /// <param name="node">The node to order next, or <c>default</c> when none is ready.</param>
    /// <returns>true when a node was taken; false when none is ready.</returns>
    public bool TryTakeNext(out TNode node) => stack.TryPop(out node);
}
