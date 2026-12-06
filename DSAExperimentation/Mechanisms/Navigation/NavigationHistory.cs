using DSAExperimentation.DataStructures.Sequences.Cursors;

namespace DSAExperimentation.Mechanisms.Navigation;

// Back-and-forward navigation over a linear history - a browser's history, an editor's undo and redo, a
// document reader's trail: visiting a new item discards every item ahead of the current one and becomes
// current; going back or forward moves the current position, never past the first item or the last.
//
// The history is a cursor sequence, with the current item the one just before the cursor, and the
// sequence is a type argument over ICursorSequence because the two witnesses trade costs exactly where
// navigation spends them: CursorSequence's two stacks visit in O(1) and move k steps in O(k), while
// ArrayCursorSequence moves in O(1) and pays O(n) to discard the forward items on a visit. A history
// that is visited far more than it is walked wants the first; one walked back and forth across long
// spans wants the second.
/// <summary>A linear history with a current item, visited forward and walked back and forth.</summary>
/// <typeparam name="TItem">The items visited.</typeparam>
/// <typeparam name="TSequence">The cursor sequence holding the history.</typeparam>
public sealed class NavigationHistory<TItem, TSequence>
    where TSequence : class, ICursorSequence<TItem>
{
    private const string NotEmptyMessage = "The history's sequence must start empty.";

    private readonly TSequence _history;

    /// <summary>Starts a history at its first item.</summary>
    /// <param name="history">An empty cursor sequence the history is kept in.</param>
    /// <param name="first">The item the history starts at, which going back never passes.</param>
    /// <exception cref="ArgumentException"><paramref name="history"/> already holds items.</exception>
    public NavigationHistory(TSequence history, TItem first)
    {
        if (history.CountBeforeCursor + history.CountAfterCursor != 0)
        {
            throw new ArgumentException(NotEmptyMessage, nameof(history));
        }

        _history = history;
        _history.InsertBeforeCursor(first);
    }

    /// <summary>The item the history is at.</summary>
    public TItem Current => _history.GetBeforeCursor(_history.CountBeforeCursor - 1);

    /// <summary>How many items lie behind the current one.</summary>
    public int BackCount => _history.CountBeforeCursor - 1;

    /// <summary>How many items lie ahead of the current one.</summary>
    public int ForwardCount => _history.CountAfterCursor;

    /// <summary>Visits a new item: every item ahead of the current one is discarded and the new item becomes current.</summary>
    /// <param name="item">The item visited.</param>
    public void Visit(TItem item)
    {
        _history.ClearAfterCursor();
        _history.InsertBeforeCursor(item);
    }

    /// <summary>Goes back up to a number of steps, stopping at the first item.</summary>
    /// <param name="steps">The most steps to go back, at least 0.</param>
    /// <returns>The item the history is at afterwards.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="steps"/> is negative.</exception>
    public TItem Back(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        _ = _history.MoveLeft(Math.Min(steps, BackCount));
        return Current;
    }

    /// <summary>Goes forward up to a number of steps, stopping at the last item.</summary>
    /// <param name="steps">The most steps to go forward, at least 0.</param>
    /// <returns>The item the history is at afterwards.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="steps"/> is negative.</exception>
    public TItem Forward(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        _ = _history.MoveRight(steps);
        return Current;
    }
}
