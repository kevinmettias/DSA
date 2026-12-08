using DSAExperimentation.DataStructures.Sequences.Arrays;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Stacks;

// A stack with a stated capacity over a buffer the caller supplies (program C, C2: explicit execution
// stacks). The capacity is the caller's bound, separate from the buffer's own - a growable buffer bounded
// at n, or a fixed one sized to n - and TryPush refuses past it by returning false rather than throwing,
// so an algorithm running out of stack can report which stack ran out and stop with a defined partial
// result. Push, the IStack form, throws instead, for a caller that sized the stack as a precondition.
//
// The elements stay in the buffer, bottom first: ElementAt reads them without popping, so after a run
// that stopped for want of stack the caller can inspect what was on it (a depth-first walk's open path).
// Copies share the buffer, as the buffers' copies do; the capacity is a value.
/// <summary>A stack over a caller-supplied buffer, holding at most a stated capacity and refusing a push past it.</summary>
/// <typeparam name="TElement">The element type.</typeparam>
/// <typeparam name="TBuffer">The buffer the elements live in.</typeparam>
public readonly struct BoundedStack<TElement, TBuffer> : IStack<TElement>
    where TBuffer : struct, IIndexedBuffer<TElement>
{
    private const string FullMessage = "The stack is at its capacity.";
    private const string EmptyMessage = "The stack is empty.";

    private readonly TBuffer _buffer;

    /// <summary>Makes a stack over a buffer, bounded at a capacity.</summary>
    /// <param name="buffer">The buffer the elements live in; it should start empty.</param>
    /// <param name="capacity">The most elements the stack holds; a fixed buffer must hold at least this many.</param>
    /// <exception cref="ArgumentOutOfRangeException">The capacity is negative.</exception>
    public BoundedStack(TBuffer buffer, int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        _buffer = buffer;
        Capacity = capacity;
    }

    /// <summary>Gets the most elements the stack holds.</summary>
    public int Capacity { get; }

    /// <inheritdoc/>
    public int Count => _buffer.Count;

    /// <summary>Puts an element on top unless the stack is full.</summary>
    /// <param name="item">The element.</param>
    /// <returns>True when it was pushed; false, changing nothing, when the stack is at its capacity.</returns>
    public bool TryPush(TElement item)
    {
        if (_buffer.Count >= Capacity)
        {
            return false;
        }

        _buffer.Add(item);
        return true;
    }

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The stack is at its capacity.</exception>
    public void Push(TElement item)
    {
        if (!TryPush(item))
        {
            throw new InvalidOperationException(FullMessage);
        }
    }

    /// <inheritdoc/>
    public bool TryPeek(out TElement item)
    {
        if (_buffer.Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true, the TryGet contract.
            item = default!;
            return false;
        }

        item = _buffer.Get(_buffer.Count - 1);
        return true;
    }

    /// <inheritdoc/>
    public bool TryPop(out TElement item)
    {
        if (!TryPeek(out item))
        {
            return false;
        }

        _buffer.RemoveLast();
        return true;
    }

    /// <summary>Replaces the top element, as a frame whose cursor has advanced is written back.</summary>
    /// <param name="item">The new top element.</param>
    /// <exception cref="InvalidOperationException">The stack is empty.</exception>
    public void ReplaceTop(TElement item)
    {
        if (_buffer.Count == 0)
        {
            throw new InvalidOperationException(EmptyMessage);
        }

        _buffer.Set(_buffer.Count - 1, item);
    }

    /// <summary>Reads an element without popping, counting from the bottom.</summary>
    /// <param name="index">The position from the bottom, from 0 below <see cref="Count"/>.</param>
    /// <returns>The element there.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The position is not on the stack.</exception>
    public TElement ElementAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _buffer.Count);
        return _buffer.Get(index);
    }

    /// <summary>Empties the stack, keeping the buffer for reuse.</summary>
    public void Clear()
    {
        while (_buffer.Count > 0)
        {
            _buffer.RemoveLast();
        }
    }
}
