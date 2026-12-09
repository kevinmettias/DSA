namespace DSAExperimentation.DataStructures.Sequences.Deques;

// The problem-minimal deque (program S, rung 7; IDeque): one list, its back the list's end and its front the list's
// start - a back operation O(1), a front operation a shift of every item, O(n). What a stack-heavy caller can use
// as a deque without paying for both ends, and what a queue-heavy one must not.
/// <summary>A double-ended queue over one list, whose front operations shift every item.</summary>
/// <typeparam name="Element">The item type.</typeparam>
public sealed class ShiftingDeque<Element> : IDeque<Element>
{
    private readonly List<Element> _items = [];

    /// <inheritdoc/>
    public int Count => _items.Count;

    /// <inheritdoc/>
    public void PushFront(Element item) => _items.Insert(0, item);

    /// <inheritdoc/>
    public void PushBack(Element item) => _items.Add(item);

    /// <inheritdoc/>
    public bool TryPeekFront(out Element item) => TryRead(0, out item);

    /// <inheritdoc/>
    public bool TryPeekBack(out Element item) => TryRead(_items.Count - 1, out item);

    /// <inheritdoc/>
    public bool TryPopFront(out Element item) => TryTake(0, out item);

    /// <inheritdoc/>
    public bool TryPopBack(out Element item) => TryTake(_items.Count - 1, out item);

    // The item at an end, when there is one.
    private bool TryRead(int index, out Element item)
    {
        if (_items.Count == 0)
        {
            // presumption: allow -- item is only meaningful when this returns true, the TryGetValue out-parameter
            // contract every deque here mirrors.
            item = default!;

            return false;
        }

        item = _items[index];

        return true;
    }

    // The item at an end taken out, when there is one.
    private bool TryTake(int index, out Element item)
    {
        if (!TryRead(index, out item))
        {
            return false;
        }

        _items.RemoveAt(index);

        return true;
    }
}
