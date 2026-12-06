namespace DSAExperimentation.DataStructures.Sequences.Cursors;

// The review's cursor capability, the index-backed strategy: one contiguous store and an integer
// position. A move is O(1) - only the position changes - while an edit shifts the elements after the
// cursor, O(n), the mirror image of CursorSequence's two-stack form. It is the configuration LC 1472's
// browser history wanted when measured: its jumps of k pages cost O(k) transfers in the two-stack
// form and O(1) here, at the price of an insert shifting the remainder.
/// <summary>A cursor sequence over one contiguous store, moving the cursor in constant time.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public sealed class ArrayCursorSequence<Element> : ICursorSequence<Element>
{
    private readonly List<Element> _items = [];
    private int _cursor;

    /// <summary>The number of elements before the cursor, which is the cursor's position.</summary>
    public int CountBeforeCursor => _cursor;

    /// <summary>The number of elements after the cursor.</summary>
    public int CountAfterCursor => _items.Count - _cursor;

    /// <summary>Inserts an element immediately before the cursor, shifting the elements after it.</summary>
    /// <param name="item">The element to insert.</param>
    public void InsertBeforeCursor(Element item)
    {
        _items.Insert(_cursor, item);
        _cursor++;
    }

    /// <summary>Removes up to a number of the elements immediately before the cursor.</summary>
    /// <param name="maxCount">The most elements to remove, at least 0.</param>
    /// <returns>How many were removed: fewer than asked when fewer precede the cursor.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxCount"/> is negative.</exception>
    public int RemoveBeforeCursor(int maxCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxCount);

        var removed = Math.Min(maxCount, _cursor);

        if (removed > 0)
        {
            _items.RemoveRange(_cursor - removed, removed);
            _cursor -= removed;
        }

        return removed;
    }

    /// <summary>Moves the cursor left across up to a number of elements, stopping at the start.</summary>
    /// <param name="maxSteps">The most elements to cross, at least 0.</param>
    /// <returns>How many elements the cursor crossed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxSteps"/> is negative.</exception>
    public int MoveLeft(int maxSteps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxSteps);

        var steps = Math.Min(maxSteps, _cursor);
        _cursor -= steps;
        return steps;
    }

    /// <summary>Moves the cursor right across up to a number of elements, stopping at the end.</summary>
    /// <param name="maxSteps">The most elements to cross, at least 0.</param>
    /// <returns>How many elements the cursor crossed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxSteps"/> is negative.</exception>
    public int MoveRight(int maxSteps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxSteps);

        var steps = Math.Min(maxSteps, _items.Count - _cursor);
        _cursor += steps;
        return steps;
    }

    /// <summary>Removes every element after the cursor.</summary>
    public void ClearAfterCursor() => _items.RemoveRange(_cursor, _items.Count - _cursor);

    /// <summary>Reads an element before the cursor by its position from the start of the sequence.</summary>
    /// <param name="index">The 0-based position, below <see cref="CountBeforeCursor"/>.</param>
    /// <returns>The element at that position.</returns>
    public Element GetBeforeCursor(int index) => _items[index];
}
