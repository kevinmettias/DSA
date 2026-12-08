namespace DSAExperimentation.DataStructures.Graphs.Cursors;

// The frame cursor that keeps only a resumable position (C1, option (b)): the frame holds the plain
// value IResumableChildren.Start gave, and each step re-reads the node's children view from the adjacency
// and hands it the position. The frame carries no reference into the representation at all, so it is as
// small as the position; the cost is reading the view again per step, which for a witness whose view
// wraps the node (the hashed trie's) is free.
/// <summary>A frame cursor that stores only a resumable position and re-reads the children view per step.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSuccessors">The adjacency.</typeparam>
/// <typeparam name="TChildren">The adjacency's children view, resumable.</typeparam>
/// <typeparam name="TState">The view's stored position.</typeparam>
public struct ResumedFrameCursor<TVertex, TSuccessors, TChildren, TState> : IFrameCursor<ResumedFrameCursor<TVertex, TSuccessors, TChildren, TState>, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IResumableChildren<TVertex, TState>
    where TState : struct
{
    private TState _state;

    private ResumedFrameCursor(TState state) => _state = state;

    /// <inheritdoc/>
    public static ResumedFrameCursor<TVertex, TSuccessors, TChildren, TState> Open(TSuccessors successors, TVertex node) =>
        new(successors.Successors(node).Start());

    /// <inheritdoc/>
    public bool TryNext(TSuccessors successors, TVertex node, out TVertex child) =>
        successors.Successors(node).TryNext(ref _state, out child);
}
