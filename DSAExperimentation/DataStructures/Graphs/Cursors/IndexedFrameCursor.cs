namespace DSAExperimentation.DataStructures.Graphs.Cursors;

// The frame cursor over any children view: the view and the next index, each child read by Get. It is
// what the recursive depth-first walk keeps in each of its stack frames, so it costs what Get costs - O(1)
// over an array, O(i) over a hash map's i-th entry.
/// <summary>A frame cursor that reads a node's children by index.</summary>
/// <typeparam name="TVertex">The vertex type.</typeparam>
/// <typeparam name="TSuccessors">The adjacency.</typeparam>
/// <typeparam name="TChildren">The adjacency's children view.</typeparam>
public struct IndexedFrameCursor<TVertex, TSuccessors, TChildren> : IFrameCursor<IndexedFrameCursor<TVertex, TSuccessors, TChildren>, TVertex, TSuccessors, TChildren>
    where TVertex : notnull
    where TSuccessors : struct, ISuccessors<TVertex, TChildren>
    where TChildren : struct, IChildren<TVertex>
{
    private readonly TChildren _children;
    private int _next;

    private IndexedFrameCursor(TChildren children)
    {
        _children = children;
        _next = 0;
    }

    /// <inheritdoc/>
    public static IndexedFrameCursor<TVertex, TSuccessors, TChildren> Open(TSuccessors successors, TVertex node) =>
        new(successors.Successors(node));

    /// <inheritdoc/>
    public bool TryNext(TSuccessors successors, TVertex node, out TVertex child)
    {
        if (_next == _children.Count)
        {
            // presumption: allow -- child is only meaningful when this returns true, the TryGet contract.
            child = default!;
            return false;
        }

        child = _children.Get(_next++);
        return true;
    }
}
