namespace DSAExperimentation.DataStructures.Graphs.Cursors;

// The frame cursor that carries the children view beside the resumable position (C1, option (a)): a
// plain value cursor, the view read once when the frame opens and kept. It is ResumedFrameCursor with the
// view bundled in - larger by the view, and needing no re-read - which is all option (a) adds over (b).
/// <summary>A frame cursor that keeps the children view and a resumable position together, as one value.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSuccessors">The adjacency.</typeparam>
/// <typeparam name="TChildren">The adjacency's children view, resumable.</typeparam>
/// <typeparam name="TState">The view's stored position.</typeparam>
public struct CarriedFrameCursor<TVertex, TSuccessors, TChildren, TState> : IFrameCursor<CarriedFrameCursor<TVertex, TSuccessors, TChildren, TState>, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IResumableChildren<TVertex, TState>
    where TState : struct
{
    private readonly TChildren _children;
    private TState _state;

    private CarriedFrameCursor(TChildren children)
    {
        _children = children;
        _state = children.Start();
    }

    /// <inheritdoc/>
    public static CarriedFrameCursor<TVertex, TSuccessors, TChildren, TState> Open(TSuccessors successors, TVertex node) =>
        new(successors.Successors(node));

    /// <inheritdoc/>
    public bool TryNext(TSuccessors successors, TVertex node, out TVertex child) => _children.TryNext(ref _state, out child);
}
