using DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Queues;

// A queue composed from two stacks (program S; the composed arm of IQueue, and the classic interview derivation):
// enqueues push onto an inbox, and a dequeue pops the outbox, refilling it - when empty - by moving the whole
// inbox across, which reverses it into arrival order. Each element is moved once, so every operation is O(1)
// amortized though a single dequeue may cost O(n). Generic in the stack, so any IStack - Stack's array,
// LinkedStack's nodes, a deque restricted to a stack - composes it: a queue built from another contract's
// implementations rather than from a buffer of its own.
/// <summary>A queue held as an inbox stack and an outbox stack.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TStack">The stack both halves are.</typeparam>
public sealed class StackPairQueue<Element, TStack> : IQueue<Element>
    where TStack : class, IStack<Element>
{
    private const string NotEmptyMessage = "A stack pair queue starts from two empty stacks.";

    private readonly TStack _inbox;
    private readonly TStack _outbox;

    /// <inheritdoc/>
    public int Count => _inbox.Count + _outbox.Count;

    /// <summary>Composes the queue from two empty stacks, which it owns.</summary>
    /// <param name="inbox">The stack enqueues push onto.</param>
    /// <param name="outbox">The stack dequeues pop from.</param>
    /// <exception cref="ArgumentException">A stack is not empty.</exception>
    public StackPairQueue(TStack inbox, TStack outbox)
    {
        ArgumentNullException.ThrowIfNull(inbox);
        ArgumentNullException.ThrowIfNull(outbox);

        if (inbox.Count + outbox.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(inbox));
        }

        _inbox = inbox;
        _outbox = outbox;
    }

    /// <inheritdoc/>
    public void Enqueue(Element item) => _inbox.Push(item);

    /// <inheritdoc/>
    public bool TryPeek(out Element item)
    {
        Refill();

        return _outbox.TryPeek(out item);
    }

    /// <inheritdoc/>
    public bool TryDequeue(out Element item)
    {
        Refill();

        return _outbox.TryPop(out item);
    }

    // Moves the inbox across when the outbox is empty, oldest arrival ending on top.
    private void Refill()
    {
        if (_outbox.Count != 0)
        {
            return;
        }

        while (_inbox.TryPop(out var item))
        {
            _outbox.Push(item);
        }
    }
}
