using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Recursion.Recurrences;

// The recursion that remembers. It is what Memoizer hands to a recurrence, and it is a recurrence itself, so it can also
// stand below a layer of another one (LayeredRecurrence) or be asked for one state after another.
//
// It owns the results, and hands itself on to the next level, so the recursion is this object all the way down. That is why
// `rest` goes unread: a run is already the recursion, and taking it from the parameter would let a caller's wrapper lead a
// branch past the memo.
/// <summary>A recurrence that works each state out once, and looks it up from then on.</summary>
/// <typeparam name="TState">The state type.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
/// <typeparam name="TMemo">Where the results are kept.</typeparam>
/// <param name="memo">The results: empty, or filled by the same recurrence.</param>
/// <param name="recurrence">The recurrence to run; a cycle among its states overflows the stack.</param>
public sealed class MemoizedRecurrence<TState, TResult, TMemo>(TMemo memo, IRecurrence<TState, TResult> recurrence)
    : IRecurrence<TState, TResult>
    where TState : notnull
    where TMemo : struct, IPropertyMap<TState, TResult>
{
    /// <inheritdoc/>
    public TResult Replay(TState state, IRecurrence<TState, TResult> rest)
    {
        if (memo.TryGetValue(state, out var known))
        {
            return known;
        }

        var result = recurrence.Replay(state, this);
        memo.Set(state, result);

        return result;
    }
}
