namespace DSAExperimentation.DataStructures.Sequences.Cursors;

// The review's cursor-access capability (the architecture review of 2026-12-04, its sequences
// discussion): a sequence with a cursor between its elements, edited and read at the cursor, the
// sequence's own "position" axis beside read/write and the endpoints. Stating the capability lets the
// two representations that answer it differ in cost profile without a caller rewriting its edits: the
// two-stack form edits in O(1) and moves in O(k), the index-backed form moves in O(1) and edits in
// O(n) - the tradeoff LC 1472's browser history measured when it declined CursorSequence.
/// <summary>A sequence with a cursor between its elements, edited at the cursor and read to its left.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public interface ICursorSequence<Element>
{
    /// <summary>The number of elements before the cursor, which is the cursor's position.</summary>
    int CountBeforeCursor { get; }

    /// <summary>The number of elements after the cursor.</summary>
    int CountAfterCursor { get; }

    /// <summary>Inserts an element immediately before the cursor, which stays just after it.</summary>
    /// <param name="item">The element to insert.</param>
    void InsertBeforeCursor(Element item);

    /// <summary>Removes up to a number of the elements immediately before the cursor.</summary>
    /// <param name="maxCount">The most elements to remove, at least 0.</param>
    /// <returns>How many were removed: fewer than asked when fewer precede the cursor.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxCount"/> is negative.</exception>
    int RemoveBeforeCursor(int maxCount);

    /// <summary>Moves the cursor left across up to a number of elements, stopping at the start.</summary>
    /// <param name="maxSteps">The most elements to cross, at least 0.</param>
    /// <returns>How many elements the cursor crossed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxSteps"/> is negative.</exception>
    int MoveLeft(int maxSteps);

    /// <summary>Moves the cursor right across up to a number of elements, stopping at the end.</summary>
    /// <param name="maxSteps">The most elements to cross, at least 0.</param>
    /// <returns>How many elements the cursor crossed.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxSteps"/> is negative.</exception>
    int MoveRight(int maxSteps);

    /// <summary>Removes every element after the cursor.</summary>
    void ClearAfterCursor();

    /// <summary>Reads an element before the cursor by its position from the start of the sequence.</summary>
    /// <param name="index">The 0-based position, below <see cref="CountBeforeCursor"/>.</param>
    /// <returns>The element at that position.</returns>
    Element GetBeforeCursor(int index);
}
