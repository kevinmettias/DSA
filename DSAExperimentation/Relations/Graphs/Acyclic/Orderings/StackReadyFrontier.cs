using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

// LIFO release: the node readied last is ordered first, so the sort follows one chain of newly
// released nodes as far as it goes before returning to older ones. The stack must start empty - a
// node already on it would be ordered without ever having become ready - which the constructor checks.
/// <summary>A ready frontier that orders nodes last-ready, first-out, over any stack.</summary>
/// <typeparam name="TNode">The node type being ordered.</typeparam>
/// <typeparam name="TStack">The stack holding the ready nodes.</typeparam>
public readonly struct StackReadyFrontier<TNode, TStack> : IReadyFrontier<TNode>
    where TStack : class, IStack<TNode>
{
    private const string NotEmptyMessage = "A ready frontier's stack must start empty.";

    private readonly TStack _stack;

    /// <summary>The number of ready nodes not yet taken.</summary>
    public int Count => _stack.Count;

    /// <summary>Creates a frontier over an empty stack.</summary>
    /// <param name="stack">An empty stack the frontier fills and drains.</param>
    /// <exception cref="ArgumentException"><paramref name="stack"/> is not empty.</exception>
    public StackReadyFrontier(TStack stack)
    {
        ArgumentNullException.ThrowIfNull(stack);

        if (stack.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(stack));
        }

        _stack = stack;
    }

    /// <summary>Adds a node ahead of every node already ready.</summary>
    /// <param name="node">The node that became ready.</param>
    public void Release(TNode node) => _stack.Push(node);

    /// <summary>Takes the node that became ready last.</summary>
    /// <param name="node">The node to order next, or <c>default</c> when none is ready.</param>
    /// <returns>true when a node was taken; false when none is ready.</returns>
    public bool TryTakeNext(out TNode node) => _stack.TryPop(out node);
}
