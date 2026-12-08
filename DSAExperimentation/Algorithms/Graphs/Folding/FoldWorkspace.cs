namespace DSAExperimentation.Algorithms.Graphs.Folding;

// The folds' reusable workspace (program S, S13; ARCHITECTURE 21's three surfaces - one that owns its
// workspace, one that accepts a reusable one, one bounded by caller storage): the result stack every
// recursive fold keeps its open vertices' child results on, which the allocating overloads build per call.
// A fold given one pushes onto it and pops back to where it began, so it is left as it was found and
// serves the next fold with the capacity the deepest fold so far grew it to; once that covers a fold, the
// fold allocates nothing for its results. A fold that throws leaves entries behind; a later fold still
// reads only its own (each works from the top it found), but they stay referenced until Clear.
/// <summary>A result stack a recursive fold borrows, so repeated folds reuse one allocation.</summary>
/// <typeparam name="TResult">The fold's result type.</typeparam>
public sealed class FoldWorkspace<TResult>
{
    internal FoldStack<TResult> Stack { get; } = new();

    /// <summary>Drops whatever a fold that threw left behind.</summary>
    public void Clear() => Stack.PopTo(0);
}
