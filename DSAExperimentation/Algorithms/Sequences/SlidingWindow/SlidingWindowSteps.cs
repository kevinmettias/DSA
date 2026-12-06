namespace DSAExperimentation.Algorithms.Sequences.SlidingWindow;

// The steps a sliding-window sweep runs (ARCHITECTURE §11.3's bundle shape, as BacktrackingSteps): a
// caller's mutable window state and the two mutations plus the feasibility test over it. Delegates
// rather than a witness, because what a window holds - a count, a sum, a set of seen values - is
// arbitrary caller code with no closed set of kinds.
//
// Each sweep states the monotonicity law it needs, and none is checked - the caller's precondition,
// the same shape as BinarySearch's sortedness. Longest and Count need feasibility preserved by
// shrinking: every subwindow of a feasible window is feasible, as "all distinct", "at most k
// distinct" and "sum at most a limit" satisfy. Shortest needs the opposite - feasibility preserved by
// growing: every superwindow of a feasible window is feasible, as "sum at least a target" does over
// positive items - because it shrinks while feasible and must know that no skipped window comes back.
/// <summary>A caller's window state and the operations a sliding-window sweep performs on it.</summary>
/// <typeparam name="TItem">The sequence's element type.</typeparam>
/// <typeparam name="TState">The mutable state the window's feasibility is read from.</typeparam>
/// <param name="State">The window's state, mutated by the two operations and read by the test.</param>
/// <param name="AddRight">Incorporates the item entering the window at its right edge.</param>
/// <param name="RemoveLeft">Removes the item leaving the window at its left edge, exactly undoing its AddRight.</param>
/// <param name="IsFeasible">Whether the window's current contents satisfy the problem's condition.</param>
public readonly record struct SlidingWindowSteps<TItem, TState>(
    TState State,
    Action<TState, TItem> AddRight,
    Action<TState, TItem> RemoveLeft,
    Func<TState, bool> IsFeasible);
