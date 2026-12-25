using DSAExperimentation.Values;

namespace DSAExperimentation.Products.Sequences.Cursors;

// The gap buffer (program S; the dedicated arm of ICursorSequence, the text editor's own structure): one array with a
// gap at the cursor, the elements before the cursor at its start and those after it at its end. An edit at the cursor
// writes into or widens the gap, O(1); a move of k elements copies them across the gap, O(k); and only a full gap grows
// the array. Where the two-stack form keeps two lists and the index-backed form shifts on every edit, this keeps one
// array and moves elements only as far as the cursor does.
/// <summary>A sequence with a cursor, kept as one array with a gap at the cursor.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public sealed class GapBufferCursorSequence<Element> : ICursorSequence<Element>
{
    private const int InitialCapacity = 16;

    // [0, _gapStart) before the cursor, [_gapStart, _gapEnd) the gap, [_gapEnd, length) after the cursor.
    private Element[] _buffer = new Element[InitialCapacity];
    private int _gapStart;
    private int _gapEnd = InitialCapacity;

    /// <inheritdoc/>
    public int CountBeforeCursor => _gapStart;

    /// <inheritdoc/>
    public int CountAfterCursor => _buffer.Length - _gapEnd;

    /// <inheritdoc/>
    public void InsertBeforeCursor(Element item)
    {
        if (_gapStart == _gapEnd)
        {
            Grow();
        }

        _buffer[_gapStart] = item;
        _gapStart++;
    }

    // An array twice as large, the elements after the cursor moved to its end so the gap widens.
    private void Grow()
    {
        var after = CountAfterCursor;
        var buffer = new Element[_buffer.Length * AlgorithmConstants.HalvingFactor];
        Array.Copy(_buffer, 0, buffer, 0, _gapStart);
        Array.Copy(_buffer, _gapEnd, buffer, buffer.Length - after, after);
        _gapEnd = buffer.Length - after;
        _buffer = buffer;
    }

    /// <inheritdoc/>
    public int RemoveBeforeCursor(int maxCount)
    {
        var removed = Math.Clamp(maxCount, 0, _gapStart);
        Array.Clear(_buffer, _gapStart - removed, removed);
        _gapStart -= removed;

        return removed;
    }

    /// <inheritdoc/>
    public int MoveLeft(int maxSteps)
    {
        var steps = Math.Clamp(maxSteps, 0, _gapStart);
        Array.Copy(_buffer, _gapStart - steps, _buffer, _gapEnd - steps, steps);
        _gapStart -= steps;
        _gapEnd -= steps;

        return steps;
    }

    /// <inheritdoc/>
    public int MoveRight(int maxSteps)
    {
        var steps = Math.Clamp(maxSteps, 0, CountAfterCursor);
        Array.Copy(_buffer, _gapEnd, _buffer, _gapStart, steps);
        _gapStart += steps;
        _gapEnd += steps;

        return steps;
    }

    /// <inheritdoc/>
    public void ClearAfterCursor()
    {
        Array.Clear(_buffer, _gapEnd, CountAfterCursor);
        _gapEnd = _buffer.Length;
    }

    /// <inheritdoc/>
    public Element GetBeforeCursor(int index)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)index, (uint)_gapStart, nameof(index));

        return _buffer[index];
    }

}
