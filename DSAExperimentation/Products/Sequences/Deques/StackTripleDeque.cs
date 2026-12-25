using DSAExperimentation.Products.Sequences.Deques.Stacks;
using DSAExperimentation.Values;

namespace DSAExperimentation.Products.Sequences.Deques;

// The two-stack deque over any stacks (program S, R8; the general end of IDeque): the front half as one stack whose top
// is the front, the back half as another whose top is the back, and a spare. When the side an operation needs is empty,
// the other side is split using stack operations alone - its newer half popped onto the spare, its older half popped
// onto the empty side, so the oldest element lands on top at the empty end, and the newer half popped back - which moves
// each element O(1) times over any sequence of operations, as TwoStackDeque's split of its lists does. It is to the deque
// what StackPairQueue is to the queue, and TwoStackDeque, with its halves fixed as two lists split by index, is its
// eliminating rung. A peek at an empty side splits too, since a stack shows only its top: the deque's contents and order
// are unchanged, only where they are held.
/// <summary>A double-ended queue kept in two injected stacks, rebalanced through a third.</summary>
/// <typeparam name="Element">The element type.</typeparam>
/// <typeparam name="TStack">The stack each half, and the spare, is.</typeparam>
public sealed class StackTripleDeque<Element, TStack> : IDeque<Element>
    where TStack : class, IStack<Element>
{
    private const string NotEmptyMessage = "A stack triple deque starts from three empty stacks.";
    private const string SharedMessage = "A stack triple deque needs three distinct stacks.";

    private readonly TStack _front;
    private readonly TStack _back;
    private readonly TStack _spare;

    /// <inheritdoc/>
    public int Count => _front.Count + _back.Count;

    /// <summary>Creates an empty deque over three empty stacks: the front half, the back half and the spare a split uses.</summary>
    /// <param name="front">The stack whose top is the front.</param>
    /// <param name="back">The stack whose top is the back.</param>
    /// <param name="spare">The stack a split holds the newer half in.</param>
    /// <exception cref="ArgumentNullException">A stack is null.</exception>
    /// <exception cref="ArgumentException">A stack holds elements, or two arguments are the same stack.</exception>
    public StackTripleDeque(TStack front, TStack back, TStack spare)
    {
        ArgumentNullException.ThrowIfNull(front);
        ArgumentNullException.ThrowIfNull(back);
        ArgumentNullException.ThrowIfNull(spare);

        if (front.Count + back.Count + spare.Count != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(front));
        }

        if (IsAnyShared(front, back, spare))
        {
            throw new ArgumentException(SharedMessage, nameof(front));
        }

        _front = front;
        _back = back;
        _spare = spare;
    }

    // Whether two of the three stacks are one object, which would make a split move elements onto their own source.
    private static bool IsAnyShared(TStack front, TStack back, TStack spare) =>
        ReferenceEquals(front, back) || ReferenceEquals(front, spare) || ReferenceEquals(back, spare);

    /// <inheritdoc/>
    public void PushFront(Element item) => _front.Push(item);

    /// <inheritdoc/>
    public void PushBack(Element item) => _back.Push(item);

    /// <inheritdoc/>
    public bool TryPeekFront(out Element item)
    {
        Refill(_front, _back);
        return _front.TryPeek(out item);
    }

    /// <inheritdoc/>
    public bool TryPeekBack(out Element item)
    {
        Refill(_back, _front);
        return _back.TryPeek(out item);
    }

    /// <inheritdoc/>
    public bool TryPopFront(out Element item)
    {
        Refill(_front, _back);
        return _front.TryPop(out item);
    }

    /// <inheritdoc/>
    public bool TryPopBack(out Element item)
    {
        Refill(_back, _front);
        return _back.TryPop(out item);
    }

    // An empty side takes the other side's older half - the elements nearest the empty end - the newer half staying.
    private void Refill(TStack near, TStack far)
    {
        if (near.Count > 0 || far.Count == 0)
        {
            return;
        }

        var moved = (far.Count + 1) / AlgorithmConstants.HalvingFactor;
        var kept = far.Count - moved;
        Move(far, _spare, kept);
        Move(far, near, moved);
        Move(_spare, far, kept);
    }

    private static void Move(TStack from, TStack to, int count)
    {
        for (var left = count; left > 0 && from.TryPop(out var item); left--)
        {
            to.Push(item);
        }
    }
}
