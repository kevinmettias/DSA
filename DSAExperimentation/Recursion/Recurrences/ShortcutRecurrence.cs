using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Recursion.Recurrences;

// Some results need no work. They were kept from before, or they follow from what is known about the state: a perfect tree
// has as many vertices as its height says, and where one side of two overlaid pictures is all black, so is the whole. This
// looks for such a result first, and leaves every other state to the recurrence. The recurrence sends what it needs through
// the same recursion, so the shortcut is tried again at each state below.
//
// Where the shortcut applies is its own to say, and it has to be sure. The result it gives must be the one the recurrence
// would have given. A result that happens to agree on the states somebody tried is not enough, because where it does not, the
// answer is wrong and nothing fails.
//
// The recurrence may have a shortcut of its own, so several are tried one after another. MemoizedRecurrence is the same step
// with the results that the run itself has worked out, which is why it writes as well as reads.
/// <summary>A recurrence that uses a result where one is known, and works out the others.</summary>
/// <typeparam name="TState">The state type.</typeparam>
/// <typeparam name="TResult">The result type.</typeparam>
/// <typeparam name="TKnown">The results that are known without work.</typeparam>
/// <param name="known">The results that are known. Each has to be the one <paramref name="otherwise"/> would give.</param>
/// <param name="otherwise">Works out a state whose result is not known.</param>
public sealed class ShortcutRecurrence<TState, TResult, TKnown>(TKnown known, IRecurrence<TState, TResult> otherwise)
    : IRecurrence<TState, TResult>
    where TState : notnull
    where TKnown : struct, IPropertySource<TState, TResult>
{
    /// <inheritdoc/>
    public TResult Replay(TState state, IRecurrence<TState, TResult> rest) =>
        known.TryGetValue(state, out var result) ? result : otherwise.Replay(state, rest);
}
